namespace Clinic.Domain.Constants
{
    /// <summary>
    /// System role constants for RBAC
    /// </summary>
    public static class Roles
    {
        public const string SuperUser = "SuperUser";
        public const string Doctor = "Doctor";
        public const string Nurse = "Nurse";
        public const string Cashier = "Cashier";
        public const string Patient = "Patient";
    }

    /// <summary>
    /// Appointment status constants
    /// </summary>
    public static class AppointmentStatus
    {
        public const string Scheduled = "Scheduled";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
        public const string NoShow = "NoShow";
    }

    /// <summary>
    /// Payment status constants
    /// </summary>
    public static class PaymentStatus
    {
        public const string Completed = "Completed";
        public const string Pending = "Pending";
        public const string Refunded = "Refunded";
    }
}
