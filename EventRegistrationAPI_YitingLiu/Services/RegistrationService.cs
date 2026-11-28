using EventRegistrationAPI_YitingLiu.Data;
using EventRegistrationAPI_YitingLiu.DTOs;
using EventRegistrationAPI_YitingLiu.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistrationAPI_YitingLiu.Services
{
    /// <summary>
    /// Implements registration persistence and enforces all four campus event business rules.
    /// </summary>
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RegistrationDto>?> GetRegistrationsByEventIdAsync(int eventId)
        {
            var ev = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (ev == null) return null;

            return ev.Registrations.Select(r => new RegistrationDto
            {
                RegistrationId = r.RegistrationId,
                EventTitle = ev.Title,
                StudentName = r.StudentName,
                Email = r.Email,
                RegisteredOn = r.RegisteredOn
            }).ToList();
        }

        public async Task<RegistrationResult> RegisterForEventAsync(int eventId, CreateRegistrationDto dto)
        {
            // Rule 1: Event must exist (404 Not Found)
            var ev = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (ev == null)
            {
                return new RegistrationResult
                {
                    Success = false,
                    StatusCode = 404,
                    ErrorMessage = "Event not found."
                };
            }

            // Rule 2: No past events (400 Bad Request)
            if (ev.EventDate <= DateTime.Now)
            {
                return new RegistrationResult
                {
                    Success = false,
                    StatusCode = 400,
                    ErrorMessage = "Registration is closed for past events."
                };
            }

            // Rule 3: No duplicate email for this event, case-insensitive (409 Conflict)
            // Checked BEFORE capacity so duplicate emails receive the duplicate message even if full
            bool alreadyRegistered = ev.Registrations
                .Any(r => r.Email.Equals(dto.Email.Trim(), StringComparison.OrdinalIgnoreCase));

            if (alreadyRegistered)
            {
                return new RegistrationResult
                {
                    Success = false,
                    StatusCode = 409,
                    ErrorMessage = "This email is already registered for this event."
                };
            }

            // Rule 4: Capacity limit check (409 Conflict)
            if (ev.Registrations.Count >= ev.Capacity)
            {
                return new RegistrationResult
                {
                    Success = false,
                    StatusCode = 409,
                    ErrorMessage = "This event is full."
                };
            }

            // All business rules passed -> create registration
            var registration = new Registration
            {
                EventId = eventId,
                StudentName = dto.StudentName.Trim(),
                Email = dto.Email.Trim(),
                RegisteredOn = DateTime.Now
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            return new RegistrationResult
            {
                Success = true,
                StatusCode = 201,
                Data = new RegistrationDto
                {
                    RegistrationId = registration.RegistrationId,
                    EventTitle = ev.Title,
                    StudentName = registration.StudentName,
                    Email = registration.Email,
                    RegisteredOn = registration.RegisteredOn
                }
            };
        }

        public async Task<bool> CancelRegistrationAsync(int registrationId)
        {
            var registration = await _context.Registrations.FindAsync(registrationId);
            if (registration == null) return false;

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}