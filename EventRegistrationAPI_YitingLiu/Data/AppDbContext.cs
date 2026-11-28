using EventRegistrationAPI_YitingLiu.Models;
using Microsoft.EntityFrameworkCore;

namespace EventRegistrationAPI_YitingLiu.Data
{
    /// Entity Framework Core database context for the Campus Event Registration system.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Event> Events => Set<Event>();
        public DbSet<Registration> Registrations => Set<Registration>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed 4 events with fixed dates (1 past, 2 future with spots, 1 full future event)
            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    EventId = 1,
                    Title = "Fall 2026 Orientation Welcome",
                    Location = "Trafalgar Student Centre",
                    EventDate = new DateTime(2026, 9, 5, 10, 0, 0),
                    Capacity = 100
                },
                new Event
                {
                    EventId = 2,
                    Title = "Cloud Computing Career Panel",
                    Location = "SCAET Auditorium",
                    EventDate = new DateTime(2027, 2, 15, 14, 0, 0),
                    Capacity = 50
                },
                new Event
                {
                    EventId = 3,
                    Title = "VIP Resume Review Workshop",
                    Location = "B-Wing Room 204",
                    EventDate = new DateTime(2027, 3, 10, 13, 0, 0),
                    Capacity = 2 // Full event once 2 registrations are seeded
                },
                new Event
                {
                    EventId = 4,
                    Title = "Spring Hackathon Kickoff",
                    Location = "HMC Atrium",
                    EventDate = new DateTime(2027, 4, 20, 9, 30, 0),
                    Capacity = 80
                }
            );

            // Seed registrations (including 2 for EventId 3 to make it full)
            modelBuilder.Entity<Registration>().HasData(
                new Registration
                {
                    RegistrationId = 1,
                    EventId = 2,
                    StudentName = "Alice Chen",
                    Email = "alice.chen@sheridancollege.ca",
                    RegisteredOn = new DateTime(2026, 11, 1, 9, 0, 0)
                },
                new Registration
                {
                    RegistrationId = 2,
                    EventId = 3,
                    StudentName = "Marcus Morgan",
                    Email = "marcus.morgan@sheridancollege.ca",
                    RegisteredOn = new DateTime(2026, 11, 2, 11, 30, 0)
                },
                new Registration
                {
                    RegistrationId = 3,
                    EventId = 3,
                    StudentName = "Supreet Kaur",
                    Email = "supreet.kaur@sheridancollege.ca",
                    RegisteredOn = new DateTime(2026, 11, 3, 15, 45, 0)
                }
            );
        }
    }
}