using System;
using System.Collections.Generic;

namespace Clinic.Domain.Entities
{
    /// <summary>
    /// Represents a patient in the clinic
    /// PatientID is the primary key (GUID)
    /// NationalID and PhoneNumber must be unique
    /// </summary>
    public class Patient
    {
        public Guid Id { get; set; }
        public string PatientNumber { get; set; } = string.Empty; // Sequential: P001, P002, etc.
        
        // Unique identifiers - these must be unique per patient
        public string NationalId { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        
        // Personal information
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = string.Empty; // Male, Female, Other
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        
        // Medical information
        public string BloodType { get; set; } = string.Empty;
        public string Allergies { get; set; } = string.Empty;
        public string ChronicConditions { get; set; } = string.Empty;
        
        // Metadata
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<PatientVisit> Visits { get; set; } = new List<PatientVisit>();
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
