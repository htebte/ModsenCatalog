using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands.Admin;

public class DeleteUserCommand : ICommand
{
    private readonly IUserService _userService;

    public string Trigger => "user-delete";
    public string Description => "Удалить пользователя из системы (Только Admin)";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => true;

    public DeleteUserCommand(IUserService userService)
    {
        _userService = userService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- УДАЛЕНИЕ ПОЛЬЗОВАТЕЛЯ ---");

        Guid id = ConsoleHelper.ReadGuid("Введите ID пользователя для удаления: ");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("ВНИМАНИЕ! Пользователь будет удален физически. Продолжить? (y/n): ");
        Console.ResetColor();

        string? confirm = Console.ReadLine()?.Trim().ToLower();

        if (confirm != "y")
        {
            ConsoleHelper.WriteInfo("Действие отменено.");
            return;
        }

        await _userService.DeleteAsync(id);

        ConsoleHelper.WriteSuccess("Пользователь полностью удален из базы данных.");
    }
}