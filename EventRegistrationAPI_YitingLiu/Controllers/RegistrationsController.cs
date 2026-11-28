using EventRegistrationAPI_YitingLiu.DTOs;
using EventRegistrationAPI_YitingLiu.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventRegistrationAPI_YitingLiu.Controllers
{
    /// <summary>
    /// API controller for managing event registrations and cancellations.
    /// </summary>
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpGet("api/events/{id}/registrations")]
        public async Task<ActionResult<IEnumerable<RegistrationDto>>> GetEventRegistrations(int id)
        {
            var registrations = await _registrationService.GetRegistrationsByEventIdAsync(id);
            if (registrations == null)
            {
                return NotFound();
            }
            return Ok(registrations);
        }

        [HttpPost("api/events/{id}/registrations")]
        public async Task<ActionResult<RegistrationDto>> RegisterForEvent(int id, CreateRegistrationDto dto)
        {
            var result = await _registrationService.RegisterForEventAsync(id, dto);

            if (!result.Success)
            {
                return result.StatusCode switch
                {
                    404 => NotFound(result.ErrorMessage),
                    400 => BadRequest(result.ErrorMessage),
                    409 => Conflict(result.ErrorMessage),
                    _ => StatusCode(result.StatusCode, result.ErrorMessage)
                };
            }

            return StatusCode(201, result.Data);
        }

        [HttpDelete("api/registrations/{id}")]
        public async Task<IActionResult> CancelRegistration(int id)
        {
            bool deleted = await _registrationService.CancelRegistrationAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}