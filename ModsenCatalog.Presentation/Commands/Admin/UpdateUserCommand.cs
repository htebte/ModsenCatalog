using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Presentation.Commands.Admin;

public class UpdateUserCommand : ICommand
{
    private readonly IUserService _userService;

    public string Trigger => "user-edit";
    public string Description => "Редактировать данные пользователя (Только Admin)";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => true;

    public UpdateUserCommand(IUserService userService)
    {
        _userService = userService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- РЕДАКТИРОВАНИЕ ПОЛЬЗОВАТЕЛЯ ---");

        Guid id = ConsoleHelper.ReadGuid("Введите ID пользователя для изменения: ");
        string username = ConsoleHelper.ReadRequiredString("Введите новое имя пользователя: ");
        string email = ConsoleHelper.ReadRequiredString("Введите новый Email: ");

        Console.Write("Введите новый пароль (оставьте пустым, чтобы не изменять): ");
        string? password = Console.ReadLine();

        UserRole role;

        while (true)
        {
            Console.Write("Укажите роль пользователя (Admin, Manager, Customer): ");

            if (Enum.TryParse(Console.ReadLine(), true, out role))
            {
                break;
            }

            ConsoleHelper.WriteWarning("Некорректная роль. Доступны: Admin, Manager, Customer.");
        }

        var dto = new UserCreateDto(username, email, password ?? string.Empty, role);

        await _userService.UpdateAsync(id, dto);

        ConsoleHelper.WriteSuccess("Данные пользователя успешно обновлены.");
    }
}