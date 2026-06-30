namespace ModsenCatalog.Presentation.Commands;

public class LogoutCommand : ICommand
{
    private readonly UserSession _session;

    public string Trigger => "logout";
    public string Description => "Выйти из аккаунта";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public LogoutCommand(UserSession session)
    {
        _session = session;
    }

    public Task ExecuteAsync()
    {
        Console.WriteLine($"Пользователь {_session.CurrentUser!.Username} вышел из системы.");

        _session.Logout();

        return Task.CompletedTask;
    }
}