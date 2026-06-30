using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Presentation.Commands.Admin;

public class CreateUserCommand : ICommand
{
    private readonly IUserService _userService;

    public string Trigger => "user-create";
    public string Description => "Добавить нового пользователя (Только Admin)";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => true;

    public CreateUserCommand(IUserService userService)
    {
        _userService = userService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- СОЗДАНИЕ ПОЛЬЗОВАТЕЛЯ ---");

        string username = ConsoleHelper.ReadRequiredString("Введите уникальное имя пользователя: ");
        string email = ConsoleHelper.ReadRequiredString("Введите Email: ");
        string password = ConsoleHelper.ReadRequiredString("Введите пароль: ");

        UserRole role;
        while (true)
        {
            Console.Write("Введите роль (Admin, Manager, Customer): ");

            if (Enum.TryParse(Console.ReadLine(), true, out role))
            {
                break;
            }

            ConsoleHelper.WriteWarning("Некорректная роль. Попробуйте еще раз.");
        }

        var dto = new UserCreateDto(username, email, password, role);

        var result = await _userService.CreateAsync(dto);

        ConsoleHelper.WriteSuccess($"Пользователь {result.Username} успешно создан с ID: {result.Id}");
    }
}