using System;
using System.Collections.Generic;

namespace Clinic.Domain.Entities
{
    /// <summary>
    /// Represents a patient visit/encounter with a doctor
    /// Contains diagnosis, notes, prescriptions, etc.
    /// </summary>
    public class PatientVisit
    {
        public Guid Id { get; set; }
        
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
        
        public Guid DoctorId { get; set; }
        public User Doctor { get; set; } = null!;
        
        public Guid? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }
        
        public DateTime VisitDate { get; set; }
        
        // Clinical information
        public string ChiefComplaint { get; set; } = string.Empty;
        public string Symptoms { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string TreatmentPlan { get; set; } = string.Empty;
        public string DoctorNotes { get; set; } = string.Empty;
        
        // Vital signs
        public string VitalSigns { get; set; } = string.Empty; // JSON or structured format
        
        // Follow-up
        public DateTime? FollowUpDate { get; set; }
        public string FollowUpNotes { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
