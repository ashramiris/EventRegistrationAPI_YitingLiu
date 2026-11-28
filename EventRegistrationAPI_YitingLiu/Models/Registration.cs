using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventRegistrationAPI_YitingLiu.Models
{
    
    /// Represents an individual student or staff registration for a specific campus event.
    public class Registration
    {
        [Key]
        public int RegistrationId { get; set; }

        [ForeignKey(nameof(Event))]
        public int EventId { get; set; }

        [Required]
        public string StudentName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        public DateTime RegisteredOn { get; set; }

        // Navigation property back to the parent Event
        public Event? Event { get; set; }
    }
}