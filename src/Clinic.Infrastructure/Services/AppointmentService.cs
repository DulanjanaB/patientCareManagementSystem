using Clinic.Application.DTOs.Appointment;
using Clinic.Application.Interfaces;
using Clinic.Domain.Entities;
using Clinic.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Infrastructure.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ClinicDbContext _context;

        public AppointmentService(ClinicDbContext context)
        {
            _context = context;
        }

        public async Task<AppointmentDto> GetByIdAsync(Guid id)
        {
            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
            {
                throw new KeyNotFoundException($"Appointment with ID {id} not found");
            }

            return MapToDto(appointment);
        }

        public async Task<List<AppointmentDto>> GetAllAsync()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.Status != "Cancelled")
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.StartTime)
                .ToListAsync();

            return appointments.Select(MapToDto).ToList();
        }

        public async Task<List<AppointmentDto>> GetByPatientIdAsync(Guid patientId)
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.StartTime)
                .ToListAsync();

            return appointments.Select(MapToDto).ToList();
        }

        public async Task<List<AppointmentDto>> GetByDoctorIdAsync(Guid doctorId, DateTime? date = null)
        {
            var query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.DoctorId == doctorId);

            if (date.HasValue)
            {
                var dateUtc = DateTime.SpecifyKind(date.Value.Date, DateTimeKind.Utc);
                query = query.Where(a => a.AppointmentDate.Date == dateUtc);
            }

            var appointments = await query
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.StartTime)
                .ToListAsync();

            return appointments.Select(MapToDto).ToList();
        }

        public async Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request)
        {
            // Validate patient exists
            var patient = await _context.Patients.FindAsync(request.PatientId);
            if (patient == null || !patient.IsActive)
            {
                throw new InvalidOperationException("Patient not found or inactive");
            }

            // Validate doctor exists
            var doctor = await _context.Users.FindAsync(request.DoctorId);
            if (doctor == null || !doctor.IsActive)
            {
                throw new InvalidOperationException("Doctor not found or inactive");
            }

            // Convert appointment date to UTC for PostgreSQL compatibility
            var appointmentDateUtc = DateTime.SpecifyKind(request.AppointmentDate.Date, DateTimeKind.Utc);

            // CRITICAL: Validate that appointment falls within an active time slot
            var timeSlotExists = await _context.DoctorTimeSlots
                .AnyAsync(ts => ts.DoctorId == request.DoctorId
                    && ts.Date.Date == appointmentDateUtc
                    && ts.IsActive
                    && request.StartTime >= ts.StartTime
                    && request.EndTime <= ts.EndTime);

            if (!timeSlotExists)
            {
                throw new InvalidOperationException("The selected time is not available. Please choose from available time slots.");
            }

            // Check for conflicting appointments
            var hasConflict = await _context.Appointments
                .AnyAsync(a => a.DoctorId == request.DoctorId 
                    && a.AppointmentDate.Date == appointmentDateUtc
                    && a.Status != "Cancelled"
                    && ((request.StartTime >= a.StartTime && request.StartTime < a.EndTime)
                        || (request.EndTime > a.StartTime && request.EndTime <= a.EndTime)
                        || (request.StartTime <= a.StartTime && request.EndTime >= a.EndTime)));

            if (hasConflict)
            {
                throw new InvalidOperationException("This time slot is already booked");
            }

            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                AppointmentDate = appointmentDateUtc,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Status = "Scheduled",
                ReasonForVisit = request.ReasonForVisit,
                Notes = request.Notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(appointment.Id);
        }

        public async Task<AppointmentDto> UpdateAsync(Guid id, UpdateAppointmentRequest request)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                throw new KeyNotFoundException($"Appointment with ID {id} not found");
            }

            // Check for conflicts if time is changed
            if (appointment.AppointmentDate != request.AppointmentDate 
                || appointment.StartTime != request.StartTime 
                || appointment.EndTime != request.EndTime)
            {
                // Convert appointment date to UTC for PostgreSQL compatibility
                var appointmentDateUtc = DateTime.SpecifyKind(request.AppointmentDate.Date, DateTimeKind.Utc);
                
                // Validate that new appointment time falls within an active time slot
                var timeSlotExists = await _context.DoctorTimeSlots
                    .AnyAsync(ts => ts.DoctorId == appointment.DoctorId
                        && ts.Date.Date == appointmentDateUtc
                        && ts.IsActive
                        && request.StartTime >= ts.StartTime
                        && request.EndTime <= ts.EndTime);

                if (!timeSlotExists)
                {
                    throw new InvalidOperationException("The selected time is not available. Please choose from available time slots.");
                }

                var hasConflict = await _context.Appointments
                    .AnyAsync(a => a.Id != id
                        && a.DoctorId == appointment.DoctorId
                        && a.AppointmentDate.Date == appointmentDateUtc
                        && a.Status != "Cancelled"
                        && ((request.StartTime >= a.StartTime && request.StartTime < a.EndTime)
                            || (request.EndTime > a.StartTime && request.EndTime <= a.EndTime)
                            || (request.StartTime <= a.StartTime && request.EndTime >= a.EndTime)));

                if (hasConflict)
                {
                    throw new InvalidOperationException("This time slot is already booked");
                }
            }

            appointment.AppointmentDate = DateTime.SpecifyKind(request.AppointmentDate.Date, DateTimeKind.Utc);
            appointment.StartTime = request.StartTime;
            appointment.EndTime = request.EndTime;
            appointment.Status = request.Status;
            appointment.ReasonForVisit = request.ReasonForVisit;
            appointment.Notes = request.Notes;
            appointment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(appointment.Id);
        }

        public async Task<bool> CancelAsync(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return false;
            }

            appointment.Status = "Cancelled";
            appointment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CompleteAsync(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return false;
            }

            appointment.Status = "Completed";
            appointment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> MarkNoShowAsync(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return false;
            }

            appointment.Status = "No-Show";
            appointment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<DoctorScheduleDto> GetDoctorScheduleAsync(Guid doctorId, DateTime date)
        {
            var doctor = await _context.Users.FindAsync(doctorId);
            if (doctor == null)
            {
                throw new KeyNotFoundException($"Doctor with ID {doctorId} not found");
            }

            var appointments = await GetByDoctorIdAsync(doctorId, date);

            // Generate time slots (8 AM to 6 PM, 30-minute slots)
            var availableSlots = new List<TimeSlot>();
            var workStart = new TimeSpan(8, 0, 0);
            var workEnd = new TimeSpan(18, 0, 0);
            var slotDuration = TimeSpan.FromMinutes(30);

            for (var time = workStart; time < workEnd; time += slotDuration)
            {
                var slotEnd = time.Add(slotDuration);
                var isAvailable = !appointments.Any(a =>
                    (time >= a.StartTime && time < a.EndTime) ||
                    (slotEnd > a.StartTime && slotEnd <= a.EndTime) ||
                    (time <= a.StartTime && slotEnd >= a.EndTime));

                availableSlots.Add(new TimeSlot
                {
                    StartTime = time.ToString(@"hh\:mm"),
                    EndTime = slotEnd.ToString(@"hh\:mm"),
                    IsAvailable = isAvailable
                });
            }

            return new DoctorScheduleDto
            {
                DoctorId = doctorId,
                DoctorName = $"{doctor.FirstName} {doctor.LastName}",
                Appointments = appointments,
                AvailableSlots = availableSlots
            };
        }

        public async Task<List<AppointmentDto>> GetTodayAppointmentsAsync()
        {
            var today = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.AppointmentDate.Date == today && a.Status != "Cancelled")
                .OrderBy(a => a.StartTime)
                .ToListAsync();

            return appointments.Select(MapToDto).ToList();
        }

        public async Task<List<AppointmentDto>> GetUpcomingAppointmentsAsync(int days = 7)
        {
            var startDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
            var endDate = DateTime.SpecifyKind(startDate.AddDays(days), DateTimeKind.Utc);

            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.AppointmentDate.Date >= startDate 
                    && a.AppointmentDate.Date <= endDate 
                    && a.Status == "Scheduled")
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.StartTime)
                .ToListAsync();

            return appointments.Select(MapToDto).ToList();
        }

        public async Task<bool> UpdateStatusAsync(Guid id, string status)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return false;
            }

            appointment.Status = status;
            appointment.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<TimeSlot>> GetAvailableTimeSlotsAsync(Guid doctorId, DateTime date)
        {
            var dateUtc = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
            
            // Get doctor's appointments for the date
            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId 
                    && a.AppointmentDate.Date == dateUtc 
                    && a.Status != "Cancelled")
                .OrderBy(a => a.StartTime)
                .ToListAsync();

            // Generate time slots from 9 AM to 5 PM with 30-minute intervals
            var slots = new List<TimeSlot>();
            var startHour = 9;
            var endHour = 17;
            var slotDuration = 30; // minutes

            for (int hour = startHour; hour < endHour; hour++)
            {
                for (int minute = 0; minute < 60; minute += slotDuration)
                {
                    var slotStart = new TimeSpan(hour, minute, 0);
                    var slotEnd = slotStart.Add(TimeSpan.FromMinutes(slotDuration));

                    // Check if slot overlaps with any existing appointment
                    var hasConflict = appointments.Any(a =>
                        (slotStart >= a.StartTime && slotStart < a.EndTime) ||
                        (slotEnd > a.StartTime && slotEnd <= a.EndTime) ||
                        (slotStart <= a.StartTime && slotEnd >= a.EndTime));

                    if (!hasConflict && slotEnd <= new TimeSpan(endHour, 0, 0))
                    {
                        slots.Add(new TimeSlot
                        {
                            StartTime = slotStart.ToString(@"hh\:mm"),
                            EndTime = slotEnd.ToString(@"hh\:mm"),
                            IsAvailable = true
                        });
                    }
                }
            }

            return slots;
        }

        public async Task<List<object>> GetDoctorsAsync()
        {
            var doctors = await _context.UserRoles
                .Include(ur => ur.User)
                .Include(ur => ur.Role)
                .Where(ur => ur.Role.Name == "Doctor" && ur.User.IsActive)
                .Select(ur => new
                {
                    id = ur.User.Id,
                    firstName = ur.User.FirstName,
                    lastName = ur.User.LastName,
                    email = ur.User.Email
                })
                .Cast<object>()
                .ToListAsync();

            return doctors;
        }

        private static AppointmentDto MapToDto(Appointment appointment)
        {
            return new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                PatientName = $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
                DoctorId = appointment.DoctorId,
                DoctorName = $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
                AppointmentDate = appointment.AppointmentDate,
                StartTime = appointment.StartTime,
                EndTime = appointment.EndTime,
                Status = appointment.Status,
                ReasonForVisit = appointment.ReasonForVisit,
                Notes = appointment.Notes,
                CreatedAt = appointment.CreatedAt
            };
        }
    }
}
