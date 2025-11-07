using EventEase.Models;

namespace EventEase.Services;

public class EventService
{
    private readonly List<Registration> _registrations = new();
    private string? _currentUserEmail;

    public event Action? OnChange;

    public IReadOnlyList<Registration> Registrations => _registrations.AsReadOnly();
    public string? CurrentUserEmail => _currentUserEmail;

    public void Register(Registration reg)
    {
        _registrations.Add(reg);
        _currentUserEmail = reg.Email;
        OnChange?.Invoke();
    }

    public int GetAttendanceCount(int eventId)
        => _registrations.Count(r => r.EventId == eventId);

    public bool IsRegistered(int eventId, string email)
        => _registrations.Any(r => r.EventId == eventId && r.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
}