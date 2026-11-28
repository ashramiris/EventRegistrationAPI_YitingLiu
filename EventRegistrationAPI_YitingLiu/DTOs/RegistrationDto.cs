namespace EventRegistrationAPI_YitingLiu.DTOs
{
    /// <summary>
    /// Data Transfer Object returned when viewing event registrations.
    /// </summary>
    public class RegistrationDto
    {
        public int RegistrationId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime RegisteredOn { get; set; }
    }
}