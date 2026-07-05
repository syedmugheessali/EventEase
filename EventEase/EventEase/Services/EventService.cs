using EventEase.Models;

namespace EventEase.Services
{
    /// <summary>
    /// Singleton in-memory "database" of events. In a real app this would
    /// call an API or EF Core DbContext. Kept simple here so the focus stays
    /// on Blazor component structure, binding, routing, and validation.
    /// </summary>
    public class EventService
    {
        private readonly List<EventItem> _events = new()
        {
            new EventItem
            {
                Id = 1,
                Name = "Tech Career Fair 2026",
                Description = "Meet recruiters from top tech companies and explore internship opportunities.",
                Date = DateTime.Now.AddDays(10),
                Location = "Bahria University Auditorium",
                Capacity = 200,
                AttendeesCheckedIn = 0
            },
            new EventItem
            {
                Id = 2,
                Name = "AI & Machine Learning Workshop",
                Description = "Hands-on workshop covering practical AI/ML fundamentals for students.",
                Date = DateTime.Now.AddDays(18),
                Location = "Computer Lab 3",
                Capacity = 60,
                AttendeesCheckedIn = 0
            },
            new EventItem
            {
                Id = 3,
                Name = "Freelancing & Digital Marketing Meetup",
                Description = "Learn how to build a freelance career and grow an online presence.",
                Date = DateTime.Now.AddDays(25),
                Location = "Seminar Hall B",
                Capacity = 100,
                AttendeesCheckedIn = 0
            }
        };

        public List<EventItem> GetEvents() => _events;

        public EventItem? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

        public bool CheckInAttendee(int eventId)
        {
            var ev = GetEventById(eventId);
            if (ev is null) return false;

            if (ev.AttendeesCheckedIn >= ev.Capacity)
                return false; // Optimization: prevent over-capacity check-ins

            ev.AttendeesCheckedIn++;
            return true;
        }
    }
}
