using System;

namespace Clinic.Domain.Entities
{
    /// <summary>
    /// Represents a time slot that a doctor is available for appointments
    /// SuperAdmin creates these to define when appointments can be booked
    /// </summary>
    public class DoctorTimeSlot
    {
        public Guid Id { get; set; }
        
        public Guid DoctorId { get; set; }
        public User Doctor { get; set; } = null!;
        
        /// <summary>
        /// The date for this time slot
        /// </summary>
        public DateTime Date { get; set; }
        
        /// <summary>
        /// Start time of the slot
        /// </summary>
        public TimeSpan StartTime { get; set; }
        
        /// <summary>
        /// End time of the slot
        /// </summary>
        public TimeSpan EndTime { get; set; }
        
        /// <summary>
        /// Duration of appointments in this slot (in minutes)
        /// Default: 30 minutes
        /// </summary>
        public int SlotDuration { get; set; } = 30;
        
        /// <summary>
        /// Maximum number of appointments allowed in this time slot
        /// Default: 1 (calculated automatically based on duration)
        /// </summary>
        public int MaxAppointments { get; set; }
        
        /// <summary>
        /// Is this time slot active/available
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// Optional notes about the time slot (e.g., "Morning shift", "Emergency hours")
        /// </summary>
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Guid? UpdatedBy { get; set; }
        
        /// <summary>
        /// Calculates how many appointment slots are available based on duration
        /// </summary>
        public int CalculateMaxAppointments()
        {
            var totalMinutes = (EndTime - StartTime).TotalMinutes;
            return (int)(totalMinutes / SlotDuration);
        }
    }
}
