using System;

namespace Clinic.Domain.Entities
{
    /// <summary>
    /// Represents an appointment scheduled for a patient with a doctor
    /// </summary>
    public class Appointment
    {
        public Guid Id { get; set; }
        
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
        
        public Guid DoctorId { get; set; }
        public User Doctor { get; set; } = null!;
        
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        
        // Status: Scheduled, Completed, Cancelled, NoShow
        public string Status { get; set; } = "Scheduled";
        
        public string ReasonForVisit { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation to visit (when appointment is completed)
        public PatientVisit? Visit { get; set; }
    }
}
