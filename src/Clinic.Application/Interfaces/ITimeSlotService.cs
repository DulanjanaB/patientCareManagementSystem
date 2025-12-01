using Clinic.Application.DTOs.TimeSlot;

namespace Clinic.Application.Interfaces
{
    public interface ITimeSlotService
    {
        // Single time slot operations
        Task<TimeSlotDto> GetByIdAsync(Guid id);
        Task<TimeSlotDto> CreateAsync(CreateTimeSlotRequest request, Guid createdBy);
        Task<TimeSlotDto> UpdateAsync(Guid id, UpdateTimeSlotRequest request, Guid updatedBy);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ToggleActiveAsync(Guid id, Guid updatedBy);

        // Bulk operations
        Task<List<TimeSlotDto>> CreateBulkAsync(BulkCreateTimeSlotsRequest request, Guid createdBy);
        Task<bool> DeleteBulkAsync(Guid doctorId, DateTime startDate, DateTime endDate);

        // Query operations
        Task<List<TimeSlotDto>> GetByDoctorIdAsync(Guid doctorId, DateTime? startDate = null, DateTime? endDate = null);
        Task<List<TimeSlotDto>> GetByDateAsync(DateTime date);
        Task<List<TimeSlotDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<DoctorAvailabilityDto> GetDoctorAvailabilityAsync(Guid doctorId, DateTime date);

        // Availability checking
        Task<List<AvailableSlotDto>> GetAvailableSlotsForBookingAsync(Guid doctorId, DateTime date);
        Task<bool> IsSlotAvailableAsync(Guid doctorId, DateTime date, TimeSpan startTime, TimeSpan endTime);
        Task<List<DateTime>> GetDatesWithAvailabilityAsync(Guid doctorId, DateTime startDate, DateTime endDate);
    }
}
