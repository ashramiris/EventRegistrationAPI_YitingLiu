namespace EventRegistrationAPI_YitingLiu.DTOs
{
    /// <summary>
    /// Data Transfer Object returned when viewing campus events, including calculated capacity metrics.
    /// </summary>
    public class EventDto
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public int Capacity { get; set; }
        public int RegisteredCount { get; set; }
        public int SpotsLeft { get; set; }
    }
}