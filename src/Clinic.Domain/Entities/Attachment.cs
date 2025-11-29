using System;

namespace Clinic.Domain.Entities
{
    /// <summary>
    /// Represents a file attachment (max 25MB) for a patient or visit
    /// Files are stored locally on disk
    /// </summary>
    public class Attachment
    {
        public Guid Id { get; set; }
        
        public Guid? PatientId { get; set; }
        public Patient? Patient { get; set; }
        
        public Guid? VisitId { get; set; }
        public PatientVisit? Visit { get; set; }
        
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty; // MIME type
        public long FileSizeBytes { get; set; }
        public string FilePath { get; set; } = string.Empty; // Relative or absolute path on disk
        
        public string Description { get; set; } = string.Empty;
        
        public Guid UploadedBy { get; set; } // User who uploaded
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
