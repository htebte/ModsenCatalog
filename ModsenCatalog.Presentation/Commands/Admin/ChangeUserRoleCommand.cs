using ModsenCatalog.Business.Services;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Presentation.Commands.Admin;

public class ChangeUserRoleCommand : ICommand
{
    private readonly IUserService _userService;

    public string Trigger => "user-setrole";
    public string Description => "Изменить роль пользователя (Только Admin)";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => true;

    public ChangeUserRoleCommand(IUserService userService)
    {
        _userService = userService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- СМЕНА РОЛИ ПОЛЬЗОВАТЕЛЯ ---");

        Guid id = ConsoleHelper.ReadGuid("Введите ID пользователя: ");

        UserRole newRole;

        while (true)
        {
            Console.Write("Введите новую роль (Admin, Manager, Customer): ");

            if (Enum.TryParse(Console.ReadLine(), true, out newRole))
            {
                break;
            }

            ConsoleHelper.WriteWarning("Некорректная роль. Доступны: Admin, Manager, Customer.");
        }

        await _userService.ChangeRoleAsync(id, newRole);

        ConsoleHelper.WriteSuccess("Роль пользователя успешно изменена в базе данных.");
    }
}