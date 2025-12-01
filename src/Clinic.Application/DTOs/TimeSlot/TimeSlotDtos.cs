using System;

namespace Clinic.Application.DTOs.TimeSlot
{
    public class TimeSlotDto
    {
        public Guid Id { get; set; }
        public Guid DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDuration { get; set; }
        public int MaxAppointments { get; set; }
        public int BookedAppointments { get; set; }
        public int AvailableSlots { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateTimeSlotRequest
    {
        public Guid DoctorId { get; set; }
        public string Date { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public int SlotDuration { get; set; } = 30;
        public string Notes { get; set; } = string.Empty;
    }

    public class UpdateTimeSlotRequest
    {
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public int SlotDuration { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class BulkCreateTimeSlotsRequest
    {
        public Guid DoctorId { get; set; }
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public int SlotDuration { get; set; } = 30;
        public List<int> DaysOfWeek { get; set; } = new();
        public string Notes { get; set; } = string.Empty;
    }

    public class AvailableSlotDto
    {
        public string Time { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public bool IsAvailable { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class DoctorAvailabilityDto
    {
        public Guid DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public List<TimeSlotDto> TimeSlots { get; set; } = new();
        public List<AvailableSlotDto> AvailableSlots { get; set; } = new();
    }
}
