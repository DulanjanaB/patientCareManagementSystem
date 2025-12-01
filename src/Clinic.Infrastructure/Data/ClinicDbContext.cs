using Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Infrastructure.Data
{
    /// <summary>
    /// Main database context for the Patient Care Management System
    /// Configured for PostgreSQL with EF Core
    /// </summary>
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<PatientVisit> PatientVisits { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<DoctorTimeSlot> DoctorTimeSlots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
            });

            // Role configuration
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // UserRole configuration (many-to-many)
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRoles");
                entity.HasKey(e => new { e.UserId, e.RoleId });
                
                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Patient configuration with unique constraints
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patients");
                entity.HasKey(e => e.Id);
                
                // CRITICAL: Unique constraints on PatientNumber, NationalID and PhoneNumber
                entity.Property(e => e.PatientNumber).IsRequired().HasMaxLength(10);
                entity.HasIndex(e => e.PatientNumber).IsUnique();
                entity.HasIndex(e => e.NationalId).IsUnique();
                entity.HasIndex(e => e.PhoneNumber).IsUnique();
                
                entity.Property(e => e.NationalId).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Gender).HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(200);
                entity.Property(e => e.Address).HasMaxLength(500);
                entity.Property(e => e.BloodType).HasMaxLength(10);
            });

            // Appointment configuration
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.ToTable("Appointments");
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.Patient)
                    .WithMany(p => p.Appointments)
                    .HasForeignKey(e => e.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Doctor)
                    .WithMany(u => u.Appointments)
                    .HasForeignKey(e => e.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.ReasonForVisit).HasMaxLength(500);
                entity.Property(e => e.Notes).HasMaxLength(2000);
                
                entity.HasIndex(e => new { e.DoctorId, e.AppointmentDate, e.StartTime });
            });

            // PatientVisit configuration
            modelBuilder.Entity<PatientVisit>(entity =>
            {
                entity.ToTable("PatientVisits");
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.Patient)
                    .WithMany(p => p.Visits)
                    .HasForeignKey(e => e.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Doctor)
                    .WithMany()
                    .HasForeignKey(e => e.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Appointment)
                    .WithOne(a => a.Visit)
                    .HasForeignKey<PatientVisit>(e => e.AppointmentId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.HasIndex(e => new { e.PatientId, e.VisitDate });
            });

            // Prescription configuration
            modelBuilder.Entity<Prescription>(entity =>
            {
                entity.ToTable("Prescriptions");
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.Visit)
                    .WithMany(v => v.Prescriptions)
                    .HasForeignKey(e => e.VisitId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.Property(e => e.MedicationName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Dosage).HasMaxLength(100);
                entity.Property(e => e.Frequency).HasMaxLength(100);
            });

            // Attachment configuration
            modelBuilder.Entity<Attachment>(entity =>
            {
                entity.ToTable("Attachments");
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.Patient)
                    .WithMany(p => p.Attachments)
                    .HasForeignKey(e => e.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Visit)
                    .WithMany(v => v.Attachments)
                    .HasForeignKey(e => e.VisitId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FileType).HasMaxLength(100);
                entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
            });

            // Payment configuration
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payments");
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.Patient)
                    .WithMany(p => p.Payments)
                    .HasForeignKey(e => e.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Visit)
                    .WithMany(v => v.Payments)
                    .HasForeignKey(e => e.VisitId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                
                entity.HasIndex(e => new { e.PatientId, e.PaymentDate });
            });

            // AuditLog configuration
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AuditLogs");
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
                entity.Property(e => e.EntityType).HasMaxLength(100);
                entity.Property(e => e.EntityId).HasMaxLength(100);
                entity.Property(e => e.IpAddress).HasMaxLength(50);
                
                entity.HasIndex(e => new { e.UserId, e.Timestamp });
                entity.HasIndex(e => e.Timestamp);
            });

            // DoctorTimeSlot configuration
            modelBuilder.Entity<DoctorTimeSlot>(entity =>
            {
                entity.ToTable("DoctorTimeSlots");
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.Doctor)
                    .WithMany()
                    .HasForeignKey(e => e.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.Property(e => e.SlotDuration).IsRequired();
                entity.Property(e => e.MaxAppointments).IsRequired();
                entity.Property(e => e.Notes).HasMaxLength(1000);
                
                // Index to quickly find slots by doctor and date
                entity.HasIndex(e => new { e.DoctorId, e.Date, e.IsActive });
                entity.HasIndex(e => e.Date);
            });
        }
    }
}
