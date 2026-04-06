using BlazorERP.Models;

namespace BlazorERP.Services;

/// <summary>
/// In-memory session state for the current user.
/// Scoped per circuit (Blazor Server connection).
/// </summary>
public class SessionService
{
    public AppUser? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser != null;
    public bool IsAdmin => CurrentUser?.Roles.Contains("Admin") == true;

    public event Action? OnChange;

    public void SetUser(AppUser user)
    {
        CurrentUser = user;
        OnChange?.Invoke();
    }

    public void Logout()
    {
        CurrentUser = null;
        OnChange?.Invoke();
    }
}
