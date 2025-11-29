using System;

namespace Clinic.Domain.Entities
{
    /// <summary>
    /// Represents a prescription for medication given to a patient during a visit
    /// </summary>
    public class Prescription
    {
        public Guid Id { get; set; }
        
        public Guid VisitId { get; set; }
        public PatientVisit Visit { get; set; } = null!;
        
        public string MedicationName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public string Instructions { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
