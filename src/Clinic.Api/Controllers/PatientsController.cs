using Clinic.Application.DTOs.Patient;
using Clinic.Application.Interfaces;
using Clinic.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers
{
    /// <summary>
    /// Patient management controller
    /// Nursing staff can create/update patients
    /// Doctors can view patients
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly ILogger<PatientsController> _logger;

        public PatientsController(IPatientService patientService, ILogger<PatientsController> logger)
        {
            _patientService = patientService;
            _logger = logger;
        }

        /// <summary>
        /// Get all patients
        /// </summary>
        [HttpGet]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<PatientDto>>> GetAll()
        {
            try
            {
                var patients = await _patientService.GetAllAsync();
                return Ok(patients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving patients");
                return StatusCode(500, new { message = "An error occurred while retrieving patients" });
            }
        }

        /// <summary>
        /// Get patient by ID
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse},{Roles.Cashier}")]
        public async Task<ActionResult<PatientDto>> GetById(Guid id)
        {
            try
            {
                var patient = await _patientService.GetByIdAsync(id);
                return Ok(patient);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving patient {PatientId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the patient" });
            }
        }

        /// <summary>
        /// Create a new patient
        /// </summary>
        [HttpPost]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Nurse}")]
        public async Task<ActionResult<PatientDto>> Create([FromBody] CreatePatientRequest request)
        {
            try
            {
                var patient = await _patientService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
            }
            catch (InvalidOperationException ex)
            {
                // Duplicate NationalID or Phone - return 409 Conflict
                _logger.LogWarning(ex, "Duplicate patient creation attempt");
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating patient");
                return StatusCode(500, new { message = "An error occurred while creating the patient" });
            }
        }

        /// <summary>
        /// Update an existing patient
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Nurse}")]
        public async Task<ActionResult<PatientDto>> Update(Guid id, [FromBody] UpdatePatientRequest request)
        {
            try
            {
                var patient = await _patientService.UpdateAsync(id, request);
                return Ok(patient);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                // Duplicate Phone
                _logger.LogWarning(ex, "Duplicate phone during patient update");
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating patient {PatientId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the patient" });
            }
        }

        /// <summary>
        /// Delete (soft delete) a patient
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{Roles.SuperUser}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _patientService.DeleteAsync(id);
                if (!result)
                {
                    return NotFound(new { message = $"Patient with ID {id} not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting patient {PatientId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the patient" });
            }
        }

        /// <summary>
        /// Check if National ID is already in use
        /// </summary>
        [HttpGet("check-duplicate-nationalid/{nationalId}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Nurse}")]
        public async Task<ActionResult<bool>> CheckDuplicateNationalId(string nationalId, [FromQuery] Guid? excludePatientId = null)
        {
            try
            {
                var exists = await _patientService.CheckDuplicateNationalIdAsync(nationalId, excludePatientId);
                return Ok(new { exists });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking duplicate national ID");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        /// <summary>
        /// Check if phone number is already in use
        /// </summary>
        [HttpGet("check-duplicate-phone/{phoneNumber}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Nurse}")]
        public async Task<ActionResult<bool>> CheckDuplicatePhone(string phoneNumber, [FromQuery] Guid? excludePatientId = null)
        {
            try
            {
                var exists = await _patientService.CheckDuplicatePhoneAsync(phoneNumber, excludePatientId);
                return Ok(new { exists });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking duplicate phone");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }
    }
}
