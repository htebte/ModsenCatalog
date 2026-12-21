using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using ModsenCatalog.DataAccess;
using ModsenCatalog.DataAccess.Entities;
using ModsenCatalog.Business.Services;
using ModsenCatalog.Business.Events;
using ModsenCatalog.Business.Events.Models;
using ModsenCatalog.Presentation.Commands;
using BCrypt.Net;

namespace ModsenCatalog.Presentation;

public class Program
{
    public static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();

        services.AddLogging();

        services.AddSingleton<IConfiguration>(configuration);

        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Критическая ошибка: Строка подключения 'DefaultConnection' не найдена в appsettings.json.");

        services.AddDbContext<CatalogDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(UserService).Assembly));

        services.AddSingleton<UserSession>();
        services.AddSingleton<EventPublisher>();
        services.AddSingleton<CommandDispatcher>();
        services.AddTransient(provider => new Lazy<CommandDispatcher>(() => provider.GetRequiredService<CommandDispatcher>()));

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IReviewService, ReviewService>();

        RegisterCommands(services);

        var serviceProvider = services.BuildServiceProvider();

        var publisher = serviceProvider.GetRequiredService<EventPublisher>();
        ConfigureEventSubscriptions(publisher);

        try
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
            await dbContext.Database.MigrateAsync();

            if (!await dbContext.Set<User>().AnyAsync())
            {
                var defaultAdmin = new User
                {
                    Username = "user",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("1111"),
                    Role = UserRole.Admin
                };

                await dbContext.Set<User>().AddAsync(defaultAdmin);
                await dbContext.SaveChangesAsync();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[СИСТЕМНОЕ ИНФО] База данных была пуста. Создан тестовый администратор: user / 1111");
                Console.ResetColor();
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[КРИТИЧЕСКАЯ ОШИБКА БАЗЫ ДАННЫХ]: Не удалось подключиться... {ex.Message}");
            Console.ResetColor();
            return;
        }

        var session = serviceProvider.GetRequiredService<UserSession>();
        var commands = serviceProvider.GetServices<ICommand>().ToList();

        ConsoleHelper.WriteInfo("=== ДОБРО ПОЖАЛОВАТЬ В МОДСЕН-КАТАЛОГ ===");
        Console.WriteLine("Запуск системы прошел успешно. Все сервисы ядра и база данных подключены.");

        while (true)
        {
            DisplayUserStatus(session);
            DisplayAvailableCommands(commands, session);

            Console.Write("\nВведите команду: ");
            string? input = Console.ReadLine()?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(input)) continue;

            if (input == "exit" || input == "quit")
            {
                ConsoleHelper.WriteInfo("Завершение работы приложения. До свидания!");
                break;
            }

            var command = commands.FirstOrDefault(c => c.Trigger.Equals(input, StringComparison.OrdinalIgnoreCase));

            if (command == null)
            {
                ConsoleHelper.WriteWarning($"Неизвестная команда '{input}'. Используйте подсказки меню выше.");
                continue;
            }

            if (!HasAccess(command, session))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[ОТКАЗАНО В ДОСТУПЕ] У вашей учетной записи недостаточно прав для выполнения этой команды.");
                Console.ResetColor();
                continue;
            }

            try
            {
                await command.ExecuteAsync();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ОШИБКА ВЫПОЛНЕНИЯ]: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nНажмите Enter для возврата в меню...");
            Console.ReadLine();
        }
    }

    private static void RegisterCommands(IServiceCollection services)
    {
        var commandTypes = typeof(ICommand).Assembly.GetTypes()
            .Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

        foreach (var type in commandTypes)
        {
            services.AddTransient(typeof(ICommand), type);
        }
    }

    private static void ConfigureEventSubscriptions(EventPublisher publisher)
    {
        publisher.UserRoleChanged += (ev) =>
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\n[СИСТЕМНОЕ УВЕДОМЛЕНИЕ] Администратор изменил роль пользователя {ev.Username}: {ev.OldRole} -> {ev.NewRole}");
            Console.ResetColor();
        };

        publisher.UserLoggedIn += (ev) =>
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n[СИСТЕМНОЕ УВЕДОМЛЕНИЕ] Пользователь {ev.Username} успешно зашел в систему.");
            Console.ResetColor();
        };

        publisher.PriceChanged += (ev) =>
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"\n[СИСТЕМНОЕ УВЕДОМЛЕНИЕ] Изменилась цена на товар '{ev.ProductName}': {ev.OldPrice} -> {ev.NewPrice} BYN");
            Console.ResetColor();
        };

        publisher.ProductDeleted += (ev) =>
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[СИСТЕМНОЕ УВЕДОМЛЕНИЕ] Товар '{ev.ProductName}' удален из системы менеджером.");
            Console.ResetColor();
        };

        publisher.ReviewAdded += (ev) =>
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[СИСТЕМНОЕ УВЕДОМЛЕНИЕ] Система обработки отзывов: {ev.Message}");
            Console.ResetColor();
        };

        publisher.ReviewDeleted += (ev) =>
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"\n[СИСТЕМНОЕ УВЕДОМЛЕНИЕ] Система обработки отзывов: {ev.Message}");
            Console.ResetColor();
        };

        publisher.CategoryDeleted += (ev) =>
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[СИСТЕМНОЕ УВЕДОМЛЕНИЕ] Категория '{ev.CategoryName}' была безвозвратно удалена.");
            Console.ResetColor();
        };
    }

    private static void DisplayUserStatus(UserSession session)
    {
        Console.WriteLine(new string('=', 65));
        if (session.IsLoggedIn)
        {
            Console.Write("Текущая сессия: ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(session.CurrentUser!.Username);
            Console.ResetColor();
            Console.Write(" | Права доступа: ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[{session.CurrentUser.Role}]");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine("Текущий статус: Гость (Для расширенных функций выполните 'login')");
        }
        Console.WriteLine(new string('=', 65));
    }

    private static void DisplayAvailableCommands(IEnumerable<ICommand> commands, UserSession session)
    {
        Console.WriteLine("Доступные команды в рамках вашей роли:");
        foreach (var cmd in commands)
        {
            if (HasAccess(cmd, session))
            {
                Console.WriteLine($"  {cmd.Trigger.PadRight(15)} - {cmd.Description}");
            }
        }
        Console.WriteLine($"  {"exit".PadRight(15)} - Завершить сессию и выйти из приложения");
    }

    private static bool HasAccess(ICommand command, UserSession session)
    {
        if (!command.RequiresAuth) return true;
        if (!session.IsLoggedIn) return false;

        var userRole = session.CurrentUser!.Role;

        if (command.RequiresAdmin && userRole != UserRole.Admin) return false;
        if (command.RequiresManager && userRole != UserRole.Manager && userRole != UserRole.Admin) return false;

        return true;
    }
}