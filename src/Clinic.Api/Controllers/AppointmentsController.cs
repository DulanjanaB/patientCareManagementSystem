using Clinic.Application.DTOs.Appointment;
using Clinic.Application.Interfaces;
using Clinic.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(IAppointmentService appointmentService, ILogger<AppointmentsController> logger)
        {
            _appointmentService = appointmentService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<AppointmentDto>>> GetAll()
        {
            try
            {
                var appointments = await _appointmentService.GetAllAsync();
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving appointments");
                return StatusCode(500, new { message = "An error occurred while retrieving appointments" });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<AppointmentDto>> GetById(Guid id)
        {
            try
            {
                var appointment = await _appointmentService.GetByIdAsync(id);
                return Ok(appointment);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving appointment {AppointmentId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the appointment" });
            }
        }

        [HttpGet("patient/{patientId}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<AppointmentDto>>> GetByPatientId(Guid patientId)
        {
            try
            {
                var appointments = await _appointmentService.GetByPatientIdAsync(patientId);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving appointments for patient {PatientId}", patientId);
                return StatusCode(500, new { message = "An error occurred while retrieving appointments" });
            }
        }

        [HttpGet("doctor/{doctorId}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<AppointmentDto>>> GetByDoctorId(Guid doctorId, [FromQuery] DateTime? date = null)
        {
            try
            {
                var appointments = await _appointmentService.GetByDoctorIdAsync(doctorId, date);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving appointments for doctor {DoctorId}", doctorId);
                return StatusCode(500, new { message = "An error occurred while retrieving appointments" });
            }
        }

        [HttpGet("today")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<AppointmentDto>>> GetTodayAppointments()
        {
            try
            {
                var appointments = await _appointmentService.GetTodayAppointmentsAsync();
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving today's appointments");
                return StatusCode(500, new { message = "An error occurred while retrieving appointments" });
            }
        }

        [HttpGet("upcoming")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<AppointmentDto>>> GetUpcomingAppointments([FromQuery] int days = 7)
        {
            try
            {
                var appointments = await _appointmentService.GetUpcomingAppointmentsAsync(days);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving upcoming appointments");
                return StatusCode(500, new { message = "An error occurred while retrieving appointments" });
            }
        }

        [HttpGet("doctors")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<object>>> GetDoctors()
        {
            try
            {
                var doctors = await _appointmentService.GetDoctorsAsync();
                return Ok(doctors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving doctors");
                return StatusCode(500, new { message = "An error occurred while retrieving doctors" });
            }
        }

        [HttpGet("doctor/{doctorId}/schedule")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<DoctorScheduleDto>> GetDoctorSchedule(Guid doctorId, [FromQuery] DateTime date)
        {
            try
            {
                var schedule = await _appointmentService.GetDoctorScheduleAsync(doctorId, date);
                return Ok(schedule);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving doctor schedule");
                return StatusCode(500, new { message = "An error occurred while retrieving the schedule" });
            }
        }

        [HttpGet("doctors/{doctorId}/available-slots")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<TimeSlot>>> GetAvailableTimeSlots(Guid doctorId, [FromQuery] DateTime date)
        {
            try
            {
                var slots = await _appointmentService.GetAvailableTimeSlotsAsync(doctorId, date);
                return Ok(slots);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available time slots");
                return StatusCode(500, new { message = "An error occurred while retrieving available slots" });
            }
        }

        [HttpPost]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Nurse}")]
        public async Task<ActionResult<AppointmentDto>> Create([FromBody] CreateAppointmentRequest request)
        {
            try
            {
                var appointment = await _appointmentService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Failed to create appointment");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment");
                return StatusCode(500, new { message = "An error occurred while creating the appointment" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Nurse}")]
        public async Task<ActionResult<AppointmentDto>> Update(Guid id, [FromBody] UpdateAppointmentRequest request)
        {
            try
            {
                var appointment = await _appointmentService.UpdateAsync(id, request);
                return Ok(appointment);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Failed to update appointment");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating appointment {AppointmentId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the appointment" });
            }
        }

        [HttpPatch("{id}/cancel")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Nurse},{Roles.Doctor}")]
        public async Task<ActionResult> Cancel(Guid id)
        {
            try
            {
                var result = await _appointmentService.CancelAsync(id);
                if (!result)
                {
                    return NotFound(new { message = $"Appointment with ID {id} not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling appointment {AppointmentId}", id);
                return StatusCode(500, new { message = "An error occurred while cancelling the appointment" });
            }
        }

        [HttpPatch("{id}/complete")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor}")]
        public async Task<ActionResult> Complete(Guid id)
        {
            try
            {
                var result = await _appointmentService.CompleteAsync(id);
                if (!result)
                {
                    return NotFound(new { message = $"Appointment with ID {id} not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error completing appointment {AppointmentId}", id);
                return StatusCode(500, new { message = "An error occurred while completing the appointment" });
            }
        }

        [HttpPatch("{id}/no-show")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult> MarkNoShow(Guid id)
        {
            try
            {
                var result = await _appointmentService.MarkNoShowAsync(id);
                if (!result)
                {
                    return NotFound(new { message = $"Appointment with ID {id} not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking appointment {AppointmentId} as no-show", id);
                return StatusCode(500, new { message = "An error occurred while updating the appointment" });
            }
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request)
        {
            try
            {
                var result = await _appointmentService.UpdateStatusAsync(id, request.Status);
                if (!result)
                {
                    return NotFound(new { message = $"Appointment with ID {id} not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating appointment {AppointmentId} status", id);
                return StatusCode(500, new { message = "An error occurred while updating the appointment" });
            }
        }
    }

    public class UpdateStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }
}
