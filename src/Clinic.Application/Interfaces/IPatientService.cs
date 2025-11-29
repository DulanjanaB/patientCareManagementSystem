using Clinic.Application.DTOs.Patient;
using Clinic.Domain.Entities;

namespace Clinic.Application.Interfaces
{
    public interface IPatientService
    {
        Task<PatientDto> GetByIdAsync(Guid id);
        Task<List<PatientDto>> GetAllAsync();
        Task<PatientDto> CreateAsync(CreatePatientRequest request);
        Task<PatientDto> UpdateAsync(Guid id, UpdatePatientRequest request);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> CheckDuplicateNationalIdAsync(string nationalId, Guid? excludePatientId = null);
        Task<bool> CheckDuplicatePhoneAsync(string phoneNumber, Guid? excludePatientId = null);
    }
}
