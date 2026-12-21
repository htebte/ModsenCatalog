using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class LoginCommand : ICommand
{
    private readonly IUserService _userService;
    private readonly UserSession _session;

    public string Trigger => "login";
    public string Description => "Войти в систему";
    public bool RequiresAuth => false;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public LoginCommand(IUserService userService, UserSession session)
    {
        _userService = userService;
        _session = session;
    }

    public async Task ExecuteAsync()
    {
        if (_session.IsLoggedIn)
        {
            Console.WriteLine($"Вы уже вошли как {_session.CurrentUser!.Username}. Сначала выберите 'logout'.");
            return;
        }

        Console.Write("Введите имя пользователя: ");
        string? username = Console.ReadLine();

        Console.Write("Введите пароль: ");
        string? password = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new Exception("Имя пользователя и пароль не могут быть пустыми.");
        }

        Console.WriteLine("Проверка данных...");

        var user = await _userService.AuthenticateAsync(username, password);

        if (user == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Неверное имя пользователя или пароль!");
            Console.ResetColor();
            return;
        }

        _session.Login(user);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Успешный вход! Добро пожаловать, {user.Username} [Роль: {user.Role}].");
        Console.ResetColor();
    }
}