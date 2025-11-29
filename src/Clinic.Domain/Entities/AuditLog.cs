using System;

namespace Clinic.Domain.Entities
{
    /// <summary>
    /// Audit log for tracking all important operations in the system
    /// </summary>
    public class AuditLog
    {
        public Guid Id { get; set; }
        
        public Guid? UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        
        public string Action { get; set; } = string.Empty; // Create, Update, Delete, Login, etc.
        public string EntityType { get; set; } = string.Empty; // Patient, Appointment, etc.
        public string EntityId { get; set; } = string.Empty;
        
        public string Details { get; set; } = string.Empty; // JSON with change details
        public string IpAddress { get; set; } = string.Empty;
        
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
