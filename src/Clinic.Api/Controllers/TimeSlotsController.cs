using Clinic.Application.DTOs.TimeSlot;
using Clinic.Application.Interfaces;
using Clinic.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Clinic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TimeSlotsController : ControllerBase
    {
        private readonly ITimeSlotService _timeSlotService;
        private readonly ILogger<TimeSlotsController> _logger;

        public TimeSlotsController(ITimeSlotService timeSlotService, ILogger<TimeSlotsController> logger)
        {
            _timeSlotService = timeSlotService;
            _logger = logger;
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(userIdClaim ?? Guid.Empty.ToString());
        }

        /// <summary>
        /// Get a time slot by ID
        /// </summary>
        [HttpGet("{id}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<TimeSlotDto>> GetById(Guid id)
        {
            try
            {
                var timeSlot = await _timeSlotService.GetByIdAsync(id);
                return Ok(timeSlot);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving time slot {Id}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the time slot" });
            }
        }

        /// <summary>
        /// Create a new time slot (SuperUser only)
        /// </summary>
        [HttpPost]
        [Authorize(Roles = Roles.SuperUser)]
        public async Task<ActionResult<TimeSlotDto>> Create([FromBody] CreateTimeSlotRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var timeSlot = await _timeSlotService.CreateAsync(request, userId);
                return CreatedAtAction(nameof(GetById), new { id = timeSlot.Id }, timeSlot);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating time slot");
                return StatusCode(500, new { message = "An error occurred while creating the time slot" });
            }
        }

        /// <summary>
        /// Update an existing time slot (SuperUser only)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Roles = Roles.SuperUser)]
        public async Task<ActionResult<TimeSlotDto>> Update(Guid id, [FromBody] UpdateTimeSlotRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var timeSlot = await _timeSlotService.UpdateAsync(id, request, userId);
                return Ok(timeSlot);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating time slot {Id}", id);
                return StatusCode(500, new { message = "An error occurred while updating the time slot" });
            }
        }

        /// <summary>
        /// Delete a time slot (SuperUser only)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.SuperUser)]
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _timeSlotService.DeleteAsync(id);
                if (!result)
                {
                    return NotFound(new { message = "Time slot not found" });
                }
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting time slot {Id}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the time slot" });
            }
        }

        /// <summary>
        /// Toggle time slot active status (SuperUser only)
        /// </summary>
        [HttpPatch("{id}/toggle-active")]
        [Authorize(Roles = Roles.SuperUser)]
        public async Task<ActionResult> ToggleActive(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _timeSlotService.ToggleActiveAsync(id, userId);
                if (!result)
                {
                    return NotFound(new { message = "Time slot not found" });
                }
                return Ok(new { message = "Time slot status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling time slot status {Id}", id);
                return StatusCode(500, new { message = "An error occurred while updating the time slot status" });
            }
        }

        /// <summary>
        /// Create multiple time slots at once (SuperUser only)
        /// </summary>
        [HttpPost("bulk")]
        [Authorize(Roles = Roles.SuperUser)]
        public async Task<ActionResult<List<TimeSlotDto>>> CreateBulk([FromBody] BulkCreateTimeSlotsRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var timeSlots = await _timeSlotService.CreateBulkAsync(request, userId);
                return Ok(new { message = $"Successfully created {timeSlots.Count} time slots", timeSlots });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating bulk time slots");
                return StatusCode(500, new { message = "An error occurred while creating time slots" });
            }
        }

        /// <summary>
        /// Delete multiple time slots (SuperUser only)
        /// </summary>
        [HttpDelete("bulk")]
        [Authorize(Roles = Roles.SuperUser)]
        public async Task<ActionResult> DeleteBulk([FromQuery] Guid doctorId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var result = await _timeSlotService.DeleteBulkAsync(doctorId, startDate, endDate);
                if (!result)
                {
                    return NotFound(new { message = "No time slots found in the specified range" });
                }
                return Ok(new { message = "Time slots deleted successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting bulk time slots");
                return StatusCode(500, new { message = "An error occurred while deleting time slots" });
            }
        }

        /// <summary>
        /// Get time slots for a specific doctor
        /// </summary>
        [HttpGet("doctor/{doctorId}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<TimeSlotDto>>> GetByDoctor(Guid doctorId, [FromQuery] DateTime? startDate = null, [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var timeSlots = await _timeSlotService.GetByDoctorIdAsync(doctorId, startDate, endDate);
                return Ok(timeSlots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving time slots for doctor {DoctorId}", doctorId);
                return StatusCode(500, new { message = "An error occurred while retrieving time slots" });
            }
        }

        /// <summary>
        /// Get time slots for a specific date
        /// </summary>
        [HttpGet("date/{date}")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<TimeSlotDto>>> GetByDate(DateTime date)
        {
            try
            {
                var timeSlots = await _timeSlotService.GetByDateAsync(date);
                return Ok(timeSlots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving time slots for date {Date}", date);
                return StatusCode(500, new { message = "An error occurred while retrieving time slots" });
            }
        }

        /// <summary>
        /// Get time slots for a date range
        /// </summary>
        [HttpGet("date-range")]
        [Authorize(Roles = $"{Roles.SuperUser},{Roles.Doctor},{Roles.Nurse}")]
        public async Task<ActionResult<List<TimeSlotDto>>> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var timeSlots = await _timeSlotService.GetByDateRangeAsync(startDate, endDate);
                return Ok(timeSlots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving time slots for date range");
                return StatusCode(500, new { message = "An error occurred while retrieving time slots" });
            }
        }

        /// <summary>
        /// Get doctor availability for a specific date
        /// </summary>
        [HttpGet("availability/{doctorId}/{date}")]
        public async Task<ActionResult<DoctorAvailabilityDto>> GetDoctorAvailability(Guid doctorId, DateTime date)
        {
            try
            {
                var availability = await _timeSlotService.GetDoctorAvailabilityAsync(doctorId, date);
                return Ok(availability);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving doctor availability");
                return StatusCode(500, new { message = "An error occurred while retrieving doctor availability" });
            }
        }

        /// <summary>
        /// Get available slots for booking appointments
        /// </summary>
        [HttpGet("available-slots/{doctorId}/{date}")]
        public async Task<ActionResult<List<AvailableSlotDto>>> GetAvailableSlots(Guid doctorId, DateTime date)
        {
            try
            {
                var slots = await _timeSlotService.GetAvailableSlotsForBookingAsync(doctorId, date);
                return Ok(slots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available slots");
                return StatusCode(500, new { message = "An error occurred while retrieving available slots" });
            }
        }

        /// <summary>
        /// Check if a specific time slot is available
        /// </summary>
        [HttpGet("check-availability")]
        public async Task<ActionResult<bool>> CheckAvailability([FromQuery] Guid doctorId, [FromQuery] DateTime date, [FromQuery] string startTime, [FromQuery] string endTime)
        {
            try
            {
                var start = TimeSpan.Parse(startTime);
                var end = TimeSpan.Parse(endTime);
                var isAvailable = await _timeSlotService.IsSlotAvailableAsync(doctorId, date, start, end);
                return Ok(new { isAvailable });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking slot availability");
                return StatusCode(500, new { message = "An error occurred while checking availability" });
            }
        }

        /// <summary>
        /// Get dates with availability for a doctor
        /// </summary>
        [HttpGet("available-dates/{doctorId}")]
        public async Task<ActionResult<List<DateTime>>> GetAvailableDates(Guid doctorId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var dates = await _timeSlotService.GetDatesWithAvailabilityAsync(doctorId, startDate, endDate);
                return Ok(dates);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving available dates");
                return StatusCode(500, new { message = "An error occurred while retrieving available dates" });
            }
        }
    }
}
