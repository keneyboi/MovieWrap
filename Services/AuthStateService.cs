using Moviewrap.Models.Entities;

namespace Moviewrap.Services;

public class AuthStateService
{
    public UserAccount? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser is not null;

    public event Action? OnChange;

    public void SignIn(UserAccount user)
    {
        CurrentUser = user;
        OnChange?.Invoke();
    }

    public void UpdateUser(UserAccount user)
    {
        CurrentUser = user;
        OnChange?.Invoke();
    }

    public void SignOut()
    {
        CurrentUser = null;
        OnChange?.Invoke();
    }
}
