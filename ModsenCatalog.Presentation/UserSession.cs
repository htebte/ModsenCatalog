using ModsenCatalog.Business.Dtos;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Presentation;

public class UserSession
{
    public UserDto? CurrentUser { get; private set; }
    public bool IsLoggedIn => CurrentUser != null;
    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;
    public bool IsManager => CurrentUser?.Role == UserRole.Manager;
    public bool HasManagerAccess => IsAdmin || IsManager;

    public void Login(UserDto user)
    {
        CurrentUser = user;
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}