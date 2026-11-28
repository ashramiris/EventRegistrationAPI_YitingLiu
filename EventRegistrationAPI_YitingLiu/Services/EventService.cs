using EventRegistrationAPI_YitingLiu.Data;
using EventRegistrationAPI_YitingLiu.DTOs;
using EventRegistrationAPI_YitingLiu.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistrationAPI_YitingLiu.Services
{
    /// <summary>
    /// Handles database access and DTO mapping for campus events.
    /// </summary>
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EventDto>> GetAllEventsAsync()
        {
            // Retrieve all events with their registrations, sorted chronologically by EventDate
            return await _context.Events
                .Include(e => e.Registrations)
                .OrderBy(e => e.EventDate)
                .Select(e => new EventDto
                {
                    EventId = e.EventId,
                    Title = e.Title,
                    Location = e.Location,
                    EventDate = e.EventDate,
                    Capacity = e.Capacity,
                    RegisteredCount = e.Registrations.Count,
                    SpotsLeft = e.Capacity - e.Registrations.Count
                })
                .ToListAsync();
        }

        public async Task<EventDto?> GetEventByIdAsync(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (ev == null) return null;

            return new EventDto
            {
                EventId = ev.EventId,
                Title = ev.Title,
                Location = ev.Location,
                EventDate = ev.EventDate,
                Capacity = ev.Capacity,
                RegisteredCount = ev.Registrations.Count,
                SpotsLeft = ev.Capacity - ev.Registrations.Count
            };
        }
        
        public async Task<EventDto> CreateEventAsync(CreateEventDto dto)
        {
            var newEvent = new Event
            {
                Title = dto.Title,
                Location = dto.Location,
                EventDate = dto.EventDate,
                Capacity = dto.Capacity
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return new EventDto
            {
                EventId = newEvent.EventId,
                Title = newEvent.Title,
                Location = newEvent.Location,
                EventDate = newEvent.EventDate,
                Capacity = newEvent.Capacity,
                RegisteredCount = 0,
                SpotsLeft = newEvent.Capacity
            };
        }

    }
}