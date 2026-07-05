using EventEase.Models;

namespace EventEase.Services
{
    /// <summary>
    /// Scoped service (one instance per user circuit/session) that tracks
    /// the current user's registrations for this session. This is the
    /// "state management for user sessions" piece of the assignment.
    /// </summary>
    public class EventSessionState
    {
        public List<Registration> MyRegistrations { get; private set; } = new();

        // Simple event so components can react when the session state changes
        // without needing a full page reload.
        public event Action? OnChange;

        public void AddRegistration(Registration registration)
        {
            MyRegistrations.Add(registration);
            NotifyStateChanged();
        }

        public bool IsAlreadyRegistered(int eventId, string email)
        {
            return MyRegistrations.Any(r =>
                r.EventId == eventId &&
                r.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
