using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Clinic.Application.DTOs.Patient;
using Clinic.Application.Interfaces;
using Clinic.Domain.Entities;
using Clinic.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Infrastructure.Services
{
    /// <summary>
    /// Patient service implementing patient management with duplicate checking
    /// </summary>
    public class PatientService : IPatientService
    {
        private readonly ClinicDbContext _context;

        public PatientService(ClinicDbContext context)
        {
            _context = context;
        }

        public async Task<PatientDto> GetByIdAsync(Guid id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                throw new KeyNotFoundException($"Patient with ID {id} not found");
            }

            return MapToDto(patient);
        }

        public async Task<List<PatientDto>> GetAllAsync()
        {
            var patients = await _context.Patients
                .Where(p => p.IsActive)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();

            return patients.Select(MapToDto).ToList();
        }

        public async Task<PatientDto> CreateAsync(CreatePatientRequest request)
        {
            // Check for duplicate National ID
            if (await CheckDuplicateNationalIdAsync(request.NationalId))
            {
                throw new InvalidOperationException($"A patient with National ID '{request.NationalId}' already exists");
            }

            // Check for duplicate Phone Number
            if (await CheckDuplicatePhoneAsync(request.PhoneNumber))
            {
                throw new InvalidOperationException($"A patient with phone number '{request.PhoneNumber}' already exists");
            }

            // Generate sequential patient number
            var lastPatient = await _context.Patients
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();
            
            int nextNumber = 1;
            if (lastPatient != null && !string.IsNullOrEmpty(lastPatient.PatientNumber))
            {
                var numberPart = lastPatient.PatientNumber.Substring(1); // Remove 'P'
                if (int.TryParse(numberPart, out int currentNumber))
                {
                    nextNumber = currentNumber + 1;
                }
            }
            var patientNumber = $"P{nextNumber:D3}"; // P001, P002, etc.

            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                PatientNumber = patientNumber,
                NationalId = request.NationalId,
                PhoneNumber = request.PhoneNumber,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DateOfBirth = DateTime.SpecifyKind(request.DateOfBirth, DateTimeKind.Utc),
                Gender = request.Gender,
                Email = request.Email,
                Address = request.Address,
                BloodType = request.BloodType,
                Allergies = request.Allergies,
                ChronicConditions = request.ChronicConditions,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return MapToDto(patient);
        }

        public async Task<PatientDto> UpdateAsync(Guid id, UpdatePatientRequest request)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                throw new KeyNotFoundException($"Patient with ID {id} not found");
            }

            // Check for duplicate Phone Number (excluding current patient)
            if (request.PhoneNumber != patient.PhoneNumber && 
                await CheckDuplicatePhoneAsync(request.PhoneNumber, id))
            {
                throw new InvalidOperationException($"A patient with phone number '{request.PhoneNumber}' already exists");
            }

            // Update fields
            patient.PhoneNumber = request.PhoneNumber;
            patient.FirstName = request.FirstName;
            patient.LastName = request.LastName;
            patient.DateOfBirth = DateTime.SpecifyKind(request.DateOfBirth, DateTimeKind.Utc);
            patient.Gender = request.Gender;
            patient.Email = request.Email;
            patient.Address = request.Address;
            patient.BloodType = request.BloodType;
            patient.Allergies = request.Allergies;
            patient.ChronicConditions = request.ChronicConditions;
            patient.IsActive = request.IsActive;
            patient.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(patient);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return false;
            }

            // Soft delete
            patient.IsActive = false;
            patient.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CheckDuplicateNationalIdAsync(string nationalId, Guid? excludePatientId = null)
        {
            var query = _context.Patients.Where(p => p.NationalId == nationalId);
            
            if (excludePatientId.HasValue)
            {
                query = query.Where(p => p.Id != excludePatientId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> CheckDuplicatePhoneAsync(string phoneNumber, Guid? excludePatientId = null)
        {
            var query = _context.Patients.Where(p => p.PhoneNumber == phoneNumber);
            
            if (excludePatientId.HasValue)
            {
                query = query.Where(p => p.Id != excludePatientId.Value);
            }

            return await query.AnyAsync();
        }

        private static PatientDto MapToDto(Patient patient)
        {
            return new PatientDto
            {
                Id = patient.Id,
                PatientNumber = patient.PatientNumber,
                NationalId = patient.NationalId,
                PhoneNumber = patient.PhoneNumber,
                FirstName = patient.FirstName,
                LastName = patient.LastName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Email = patient.Email,
                Address = patient.Address,
                BloodType = patient.BloodType,
                Allergies = patient.Allergies,
                ChronicConditions = patient.ChronicConditions,
                IsActive = patient.IsActive,
                CreatedAt = patient.CreatedAt
            };
        }
    }
}
