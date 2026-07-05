namespace EventEase.Models
{
    /// <summary>
    /// Represents a single event shown on an Event Card.
    /// Fields here are two-way bound in EventCard.razor.
    /// </summary>
    public class EventItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now.AddDays(7);
        public string Location { get; set; } = string.Empty;
        public int Capacity { get; set; } = 50;
        public int AttendeesCheckedIn { get; set; } = 0;
    }
}
