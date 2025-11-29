using Clinic.Application.DTOs.Appointment;

namespace Clinic.Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentDto> GetByIdAsync(Guid id);
        Task<List<AppointmentDto>> GetAllAsync();
        Task<List<AppointmentDto>> GetByPatientIdAsync(Guid patientId);
        Task<List<AppointmentDto>> GetByDoctorIdAsync(Guid doctorId, DateTime? date = null);
        Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request);
        Task<AppointmentDto> UpdateAsync(Guid id, UpdateAppointmentRequest request);
        Task<bool> CancelAsync(Guid id);
        Task<bool> CompleteAsync(Guid id);
        Task<bool> MarkNoShowAsync(Guid id);
        Task<bool> UpdateStatusAsync(Guid id, string status);
        Task<DoctorScheduleDto> GetDoctorScheduleAsync(Guid doctorId, DateTime date);
        Task<List<AppointmentDto>> GetTodayAppointmentsAsync();
        Task<List<AppointmentDto>> GetUpcomingAppointmentsAsync(int days = 7);
        Task<List<TimeSlot>> GetAvailableTimeSlotsAsync(Guid doctorId, DateTime date);
        Task<List<object>> GetDoctorsAsync();
    }
}
