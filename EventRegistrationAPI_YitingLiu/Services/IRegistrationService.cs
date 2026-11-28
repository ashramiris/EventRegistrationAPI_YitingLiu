using EventRegistrationAPI_YitingLiu.DTOs;

namespace EventRegistrationAPI_YitingLiu.Services
{
    /// <summary>
    /// Represents the outcome of a registration operation, including HTTP status code and error message if failed.
    /// </summary>
    public class RegistrationResult
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string? ErrorMessage { get; set; }
        public RegistrationDto? Data { get; set; }
    }

    /// <summary>
    /// Defines operations and business rule enforcement for event registrations.
    /// </summary>
    public interface IRegistrationService
    {
        Task<IEnumerable<RegistrationDto>?> GetRegistrationsByEventIdAsync(int eventId);
        Task<RegistrationResult> RegisterForEventAsync(int eventId, CreateRegistrationDto dto);
        Task<bool> CancelRegistrationAsync(int registrationId);
    }
}