using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands.Admin;

public class ViewUsersCommand : ICommand
{
    private readonly IUserService _userService;

    public string Trigger => "user-list";
    public string Description => "Просмотреть список всех пользователей (Только Admin)";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => true;

    public ViewUsersCommand(IUserService userService)
    {
        _userService = userService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- СПИСОК ПОЛЬЗОВАТЕЛЕЙ СИСТЕМЫ ---");

        var users = await _userService.GetAllAsync();

        if (!users.Any())
        {
            Console.WriteLine("Пользователей не найдено.");
            return;
        }

        foreach (var u in users)
        {
            Console.WriteLine($"ID:       {u.Id}");
            Console.WriteLine($"Username: {u.Username}");
            Console.WriteLine($"Email:    {u.Email}");
            Console.WriteLine($"Роль:     {u.Role}");
            Console.WriteLine($"Создан:   {u.CreatedAt}");
            Console.WriteLine(new string('-', 40));
        }
    }
}