using System;

namespace Clinic.Domain.Entities
{
    /// <summary>
    /// Represents a payment made for a patient visit
    /// </summary>
    public class Payment
    {
        public Guid Id { get; set; }
        
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
        
        public Guid? VisitId { get; set; }
        public PatientVisit? Visit { get; set; }
        
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // Cash, Card, Insurance, etc.
        public string Status { get; set; } = "Completed"; // Completed, Pending, Refunded
        
        public string Description { get; set; } = string.Empty;
        public string TransactionReference { get; set; } = string.Empty;
        
        public Guid ProcessedBy { get; set; } // Cashier who processed payment
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
