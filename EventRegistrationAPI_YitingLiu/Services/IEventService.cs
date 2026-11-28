using EventRegistrationAPI_YitingLiu.DTOs;

namespace EventRegistrationAPI_YitingLiu.Services
{
    /// <summary>
    /// Defines operations for querying and creating campus events.
    /// </summary>
    public interface IEventService
    {
        Task<IEnumerable<EventDto>> GetAllEventsAsync();
        Task<EventDto?> GetEventByIdAsync(int id);
        Task<EventDto> CreateEventAsync(CreateEventDto dto);
    }
}