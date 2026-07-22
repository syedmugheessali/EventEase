namespace EventEase.Services;

public class EventSessionState
{
    private readonly HashSet<int> _registrationIds = [];
    public IReadOnlyCollection<int> RegistrationIds => _registrationIds;
    public event Action? OnChange;

    public void AddRegistration(int id) { _registrationIds.Add(id); OnChange?.Invoke(); }
    public void RemoveRegistration(int id) { _registrationIds.Remove(id); OnChange?.Invoke(); }
}
