using System.ComponentModel.DataAnnotations;

namespace EventRegistrationAPI_YitingLiu.DTOs
{
    /// <summary>
    /// Input DTO for registering a student or staff member for an event.
    /// </summary>
    public class CreateRegistrationDto
    {
        [Required(ErrorMessage = "Student name is required.")]
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
        public string Email { get; set; } = string.Empty;
    }
}