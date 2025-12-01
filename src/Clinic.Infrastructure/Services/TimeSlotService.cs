using Clinic.Application.DTOs.TimeSlot;
using Clinic.Application.Interfaces;
using Clinic.Domain.Entities;
using Clinic.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Infrastructure.Services
{
    public class TimeSlotService : ITimeSlotService
    {
        private readonly ClinicDbContext _context;

        public TimeSlotService(ClinicDbContext context)
        {
            _context = context;
        }

        public async Task<TimeSlotDto> GetByIdAsync(Guid id)
        {
            var timeSlot = await _context.DoctorTimeSlots
                .Include(ts => ts.Doctor)
                .FirstOrDefaultAsync(ts => ts.Id == id);

            if (timeSlot == null)
            {
                throw new KeyNotFoundException($"Time slot with ID {id} not found");
            }

            return await MapToDtoAsync(timeSlot);
        }

        public async Task<TimeSlotDto> CreateAsync(CreateTimeSlotRequest request, Guid createdBy)
        {
            // Parse date and time strings
            if (!DateTime.TryParse(request.Date, out var parsedDate))
            {
                throw new InvalidOperationException("Invalid date format");
            }
            var date = DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);
            if (!TimeSpan.TryParse(request.StartTime, out var startTime))
            {
                throw new InvalidOperationException("Invalid start time format");
            }
            if (!TimeSpan.TryParse(request.EndTime, out var endTime))
            {
                throw new InvalidOperationException("Invalid end time format");
            }

            // Validate doctor exists
            var doctor = await _context.Users.FindAsync(request.DoctorId);
            if (doctor == null || !doctor.IsActive)
            {
                throw new InvalidOperationException("Doctor not found or inactive");
            }

            // Validate time range
            if (startTime >= endTime)
            {
                throw new InvalidOperationException("Start time must be before end time");
            }

            // Check for overlapping time slots
            var hasOverlap = await _context.DoctorTimeSlots
                .AnyAsync(ts => ts.DoctorId == request.DoctorId
                    && ts.Date.Date == date.Date
                    && ts.IsActive
                    && ((startTime >= ts.StartTime && startTime < ts.EndTime)
                        || (endTime > ts.StartTime && endTime <= ts.EndTime)
                        || (startTime <= ts.StartTime && endTime >= ts.EndTime)));

            if (hasOverlap)
            {
                throw new InvalidOperationException("This time slot overlaps with an existing time slot for this doctor");
            }

            var timeSlot = new DoctorTimeSlot
            {
                Id = Guid.NewGuid(),
                DoctorId = request.DoctorId,
                Date = date.Date,
                StartTime = startTime,
                EndTime = endTime,
                SlotDuration = request.SlotDuration,
                Notes = request.Notes,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // Calculate max appointments
            timeSlot.MaxAppointments = timeSlot.CalculateMaxAppointments();

            _context.DoctorTimeSlots.Add(timeSlot);
            await _context.SaveChangesAsync();

            return await MapToDtoAsync(timeSlot);
        }

        public async Task<TimeSlotDto> UpdateAsync(Guid id, UpdateTimeSlotRequest request, Guid updatedBy)
        {
            // Parse time strings
            if (!TimeSpan.TryParse(request.StartTime, out var startTime))
            {
                throw new InvalidOperationException("Invalid start time format");
            }
            if (!TimeSpan.TryParse(request.EndTime, out var endTime))
            {
                throw new InvalidOperationException("Invalid end time format");
            }

            var timeSlot = await _context.DoctorTimeSlots.FindAsync(id);
            if (timeSlot == null)
            {
                throw new KeyNotFoundException($"Time slot with ID {id} not found");
            }

            // Validate time range
            if (startTime >= endTime)
            {
                throw new InvalidOperationException("Start time must be before end time");
            }

            // Check for overlapping time slots (excluding current one)
            var hasOverlap = await _context.DoctorTimeSlots
                .AnyAsync(ts => ts.Id != id
                    && ts.DoctorId == timeSlot.DoctorId
                    && ts.Date.Date == timeSlot.Date.Date
                    && ts.IsActive
                    && ((startTime >= ts.StartTime && startTime < ts.EndTime)
                        || (endTime > ts.StartTime && endTime <= ts.EndTime)
                        || (startTime <= ts.StartTime && endTime >= ts.EndTime)));

            if (hasOverlap)
            {
                throw new InvalidOperationException("This time slot overlaps with an existing time slot for this doctor");
            }

            timeSlot.StartTime = startTime;
            timeSlot.EndTime = endTime;
            timeSlot.SlotDuration = request.SlotDuration;
            timeSlot.IsActive = request.IsActive;
            timeSlot.Notes = request.Notes;
            timeSlot.UpdatedBy = updatedBy;
            timeSlot.UpdatedAt = DateTime.UtcNow;

            // Recalculate max appointments
            timeSlot.MaxAppointments = timeSlot.CalculateMaxAppointments();

            await _context.SaveChangesAsync();

            return await MapToDtoAsync(timeSlot);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var timeSlot = await _context.DoctorTimeSlots.FindAsync(id);
            if (timeSlot == null)
            {
                return false;
            }

            // Check if there are appointments booked for this time slot
            var hasAppointments = await _context.Appointments
                .AnyAsync(a => a.DoctorId == timeSlot.DoctorId
                    && a.AppointmentDate.Date == timeSlot.Date.Date
                    && a.StartTime >= timeSlot.StartTime
                    && a.EndTime <= timeSlot.EndTime
                    && a.Status != "Cancelled");

            if (hasAppointments)
            {
                throw new InvalidOperationException("Cannot delete time slot with existing appointments. Please cancel appointments first or deactivate the slot.");
            }

            _context.DoctorTimeSlots.Remove(timeSlot);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ToggleActiveAsync(Guid id, Guid updatedBy)
        {
            var timeSlot = await _context.DoctorTimeSlots.FindAsync(id);
            if (timeSlot == null)
            {
                return false;
            }

            timeSlot.IsActive = !timeSlot.IsActive;
            timeSlot.UpdatedBy = updatedBy;
            timeSlot.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<TimeSlotDto>> CreateBulkAsync(BulkCreateTimeSlotsRequest request, Guid createdBy)
        {
            // Parse date and time strings
            if (!DateTime.TryParse(request.StartDate, out var parsedStartDate))
            {
                throw new InvalidOperationException("Invalid start date format");
            }
            if (!DateTime.TryParse(request.EndDate, out var parsedEndDate))
            {
                throw new InvalidOperationException("Invalid end date format");
            }
            var startDate = DateTime.SpecifyKind(parsedStartDate, DateTimeKind.Utc);
            var endDate = DateTime.SpecifyKind(parsedEndDate, DateTimeKind.Utc);
            if (!TimeSpan.TryParse(request.StartTime, out var startTime))
            {
                throw new InvalidOperationException("Invalid start time format");
            }
            if (!TimeSpan.TryParse(request.EndTime, out var endTime))
            {
                throw new InvalidOperationException("Invalid end time format");
            }

            // Convert DaysOfWeek from int to DayOfWeek enum
            var daysOfWeek = request.DaysOfWeek.Select(d => (DayOfWeek)d).ToList();

            // Validate doctor exists
            var doctor = await _context.Users.FindAsync(request.DoctorId);
            if (doctor == null || !doctor.IsActive)
            {
                throw new InvalidOperationException("Doctor not found or inactive");
            }

            // Validate time range
            if (startTime >= endTime)
            {
                throw new InvalidOperationException("Start time must be before end time");
            }

            if (startDate > endDate)
            {
                throw new InvalidOperationException("Start date must be before or equal to end date");
            }

            var timeSlots = new List<DoctorTimeSlot>();
            var currentDate = startDate.Date;

            while (currentDate <= endDate.Date)
            {
                // Check if this day of week is in the requested list
                if (daysOfWeek.Count == 0 || daysOfWeek.Contains(currentDate.DayOfWeek))
                {
                    // Check for overlapping time slots
                    var hasOverlap = await _context.DoctorTimeSlots
                        .AnyAsync(ts => ts.DoctorId == request.DoctorId
                            && ts.Date.Date == currentDate
                            && ts.IsActive
                            && ((startTime >= ts.StartTime && startTime < ts.EndTime)
                                || (endTime > ts.StartTime && endTime <= ts.EndTime)
                                || (startTime <= ts.StartTime && endTime >= ts.EndTime)));

                    if (!hasOverlap)
                    {
                        var timeSlot = new DoctorTimeSlot
                        {
                            Id = Guid.NewGuid(),
                            DoctorId = request.DoctorId,
                            Date = currentDate,
                            StartTime = startTime,
                            EndTime = endTime,
                            SlotDuration = request.SlotDuration,
                            Notes = request.Notes,
                            CreatedBy = createdBy,
                            CreatedAt = DateTime.UtcNow,
                            IsActive = true
                        };

                        timeSlot.MaxAppointments = timeSlot.CalculateMaxAppointments();
                        timeSlots.Add(timeSlot);
                    }
                }

                currentDate = currentDate.AddDays(1);
            }

            if (timeSlots.Count == 0)
            {
                throw new InvalidOperationException("No time slots were created. All dates may have overlapping slots.");
            }

            _context.DoctorTimeSlots.AddRange(timeSlots);
            await _context.SaveChangesAsync();

            var results = new List<TimeSlotDto>();
            foreach (var slot in timeSlots)
            {
                results.Add(await MapToDtoAsync(slot));
            }

            return results;
        }

        public async Task<bool> DeleteBulkAsync(Guid doctorId, DateTime startDate, DateTime endDate)
        {
            var startDateUtc = DateTime.SpecifyKind(startDate.Date, DateTimeKind.Utc);
            var endDateUtc = DateTime.SpecifyKind(endDate.Date, DateTimeKind.Utc);
            
            var timeSlots = await _context.DoctorTimeSlots
                .Where(ts => ts.DoctorId == doctorId
                    && ts.Date.Date >= startDateUtc
                    && ts.Date.Date <= endDateUtc)
                .ToListAsync();

            if (timeSlots.Count == 0)
            {
                return false;
            }

            // Check if any have appointments
            var slotIds = timeSlots.Select(ts => ts.Id).ToList();
            foreach (var slot in timeSlots)
            {
                var hasAppointments = await _context.Appointments
                    .AnyAsync(a => a.DoctorId == slot.DoctorId
                        && a.AppointmentDate.Date == slot.Date.Date
                        && a.StartTime >= slot.StartTime
                        && a.EndTime <= slot.EndTime
                        && a.Status != "Cancelled");

                if (hasAppointments)
                {
                    throw new InvalidOperationException($"Cannot delete time slots with existing appointments. Time slot on {slot.Date:yyyy-MM-dd} has appointments.");
                }
            }

            _context.DoctorTimeSlots.RemoveRange(timeSlots);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<TimeSlotDto>> GetByDoctorIdAsync(Guid doctorId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.DoctorTimeSlots
                .Include(ts => ts.Doctor)
                .Where(ts => ts.DoctorId == doctorId);

            if (startDate.HasValue)
            {
                var startDateUtc = DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc);
                query = query.Where(ts => ts.Date.Date >= startDateUtc);
            }

            if (endDate.HasValue)
            {
                var endDateUtc = DateTime.SpecifyKind(endDate.Value.Date, DateTimeKind.Utc);
                query = query.Where(ts => ts.Date.Date <= endDateUtc);
            }

            var timeSlots = await query
                .OrderBy(ts => ts.Date)
                .ThenBy(ts => ts.StartTime)
                .ToListAsync();

            var results = new List<TimeSlotDto>();
            foreach (var slot in timeSlots)
            {
                results.Add(await MapToDtoAsync(slot));
            }

            return results;
        }

        public async Task<List<TimeSlotDto>> GetByDateAsync(DateTime date)
        {
            var dateUtc = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
            var timeSlots = await _context.DoctorTimeSlots
                .Include(ts => ts.Doctor)
                .Where(ts => ts.Date.Date == dateUtc && ts.IsActive)
                .OrderBy(ts => ts.StartTime)
                .ToListAsync();

            var results = new List<TimeSlotDto>();
            foreach (var slot in timeSlots)
            {
                results.Add(await MapToDtoAsync(slot));
            }

            return results;
        }

        public async Task<List<TimeSlotDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var startDateUtc = DateTime.SpecifyKind(startDate.Date, DateTimeKind.Utc);
            var endDateUtc = DateTime.SpecifyKind(endDate.Date, DateTimeKind.Utc);
            
            var timeSlots = await _context.DoctorTimeSlots
                .Include(ts => ts.Doctor)
                .Where(ts => ts.Date.Date >= startDateUtc && ts.Date.Date <= endDateUtc && ts.IsActive)
                .OrderBy(ts => ts.Date)
                .ThenBy(ts => ts.StartTime)
                .ToListAsync();

            var results = new List<TimeSlotDto>();
            foreach (var slot in timeSlots)
            {
                results.Add(await MapToDtoAsync(slot));
            }

            return results;
        }

        public async Task<DoctorAvailabilityDto> GetDoctorAvailabilityAsync(Guid doctorId, DateTime date)
        {
            var doctor = await _context.Users.FindAsync(doctorId);
            if (doctor == null)
            {
                throw new KeyNotFoundException($"Doctor with ID {doctorId} not found");
            }

            var timeSlots = await GetByDoctorIdAsync(doctorId, date, date);
            var availableSlots = await GetAvailableSlotsForBookingAsync(doctorId, date);

            return new DoctorAvailabilityDto
            {
                DoctorId = doctorId,
                DoctorName = $"{doctor.FirstName} {doctor.LastName}",
                Date = date,
                TimeSlots = timeSlots,
                AvailableSlots = availableSlots
            };
        }

        public async Task<List<AvailableSlotDto>> GetAvailableSlotsForBookingAsync(Guid doctorId, DateTime date)
        {
            var dateUtc = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
            
            // Get active time slots for the doctor on this date
            var timeSlots = await _context.DoctorTimeSlots
                .Where(ts => ts.DoctorId == doctorId
                    && ts.Date.Date == dateUtc
                    && ts.IsActive)
                .OrderBy(ts => ts.StartTime)
                .ToListAsync();

            if (timeSlots.Count == 0)
            {
                return new List<AvailableSlotDto>();
            }

            // Get all appointments for this doctor on this date
            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId
                    && a.AppointmentDate.Date == dateUtc
                    && a.Status != "Cancelled")
                .ToListAsync();

            var availableSlots = new List<AvailableSlotDto>();

            foreach (var timeSlot in timeSlots)
            {
                var currentTime = timeSlot.StartTime;
                var slotDuration = TimeSpan.FromMinutes(timeSlot.SlotDuration);

                while (currentTime < timeSlot.EndTime)
                {
                    var slotEnd = currentTime.Add(slotDuration);
                    
                    // Don't create a slot if it goes beyond the time slot end
                    if (slotEnd > timeSlot.EndTime)
                    {
                        break;
                    }

                    // Check if this slot conflicts with any appointment
                    var isBooked = appointments.Any(a =>
                        (currentTime >= a.StartTime && currentTime < a.EndTime) ||
                        (slotEnd > a.StartTime && slotEnd <= a.EndTime) ||
                        (currentTime <= a.StartTime && slotEnd >= a.EndTime));

                    var slot = new AvailableSlotDto
                    {
                        Time = currentTime.ToString(@"hh\:mm"),
                        StartTime = currentTime,
                        EndTime = slotEnd,
                        IsAvailable = !isBooked,
                        Reason = isBooked ? "Booked" : "Available"
                    };

                    availableSlots.Add(slot);
                    currentTime = slotEnd;
                }
            }

            return availableSlots;
        }

        public async Task<bool> IsSlotAvailableAsync(Guid doctorId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            // Check if there's an active time slot that covers this time
            var timeSlotExists = await _context.DoctorTimeSlots
                .AnyAsync(ts => ts.DoctorId == doctorId
                    && ts.Date.Date == date.Date
                    && ts.IsActive
                    && startTime >= ts.StartTime
                    && endTime <= ts.EndTime);

            if (!timeSlotExists)
            {
                return false;
            }

            // Check if there's a conflicting appointment
            var hasConflict = await _context.Appointments
                .AnyAsync(a => a.DoctorId == doctorId
                    && a.AppointmentDate.Date == date.Date
                    && a.Status != "Cancelled"
                    && ((startTime >= a.StartTime && startTime < a.EndTime)
                        || (endTime > a.StartTime && endTime <= a.EndTime)
                        || (startTime <= a.StartTime && endTime >= a.EndTime)));

            return !hasConflict;
        }

        public async Task<List<DateTime>> GetDatesWithAvailabilityAsync(Guid doctorId, DateTime startDate, DateTime endDate)
        {
            var timeSlots = await _context.DoctorTimeSlots
                .Where(ts => ts.DoctorId == doctorId
                    && ts.Date.Date >= startDate.Date
                    && ts.Date.Date <= endDate.Date
                    && ts.IsActive)
                .Select(ts => ts.Date.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            return timeSlots;
        }

        private async Task<TimeSlotDto> MapToDtoAsync(DoctorTimeSlot timeSlot)
        {
            // Count booked appointments for this time slot
            var bookedCount = await _context.Appointments
                .CountAsync(a => a.DoctorId == timeSlot.DoctorId
                    && a.AppointmentDate.Date == timeSlot.Date.Date
                    && a.StartTime >= timeSlot.StartTime
                    && a.EndTime <= timeSlot.EndTime
                    && a.Status != "Cancelled");

            return new TimeSlotDto
            {
                Id = timeSlot.Id,
                DoctorId = timeSlot.DoctorId,
                DoctorName = timeSlot.Doctor != null ? $"{timeSlot.Doctor.FirstName} {timeSlot.Doctor.LastName}" : string.Empty,
                Date = timeSlot.Date,
                StartTime = timeSlot.StartTime,
                EndTime = timeSlot.EndTime,
                SlotDuration = timeSlot.SlotDuration,
                MaxAppointments = timeSlot.MaxAppointments,
                BookedAppointments = bookedCount,
                AvailableSlots = timeSlot.MaxAppointments - bookedCount,
                IsActive = timeSlot.IsActive,
                Notes = timeSlot.Notes,
                CreatedAt = timeSlot.CreatedAt
            };
        }
    }
}
