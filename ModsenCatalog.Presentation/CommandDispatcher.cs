using ModsenCatalog.Presentation.Commands;

namespace ModsenCatalog.Presentation;

public class CommandDispatcher
{
    private readonly Dictionary<string, ICommand> _commands;
    private readonly UserSession _session;

    public CommandDispatcher(IEnumerable<ICommand> commands, UserSession session)
    {
        _session = session;
        _commands = commands.ToDictionary(c => c.Trigger.Trim().ToLower(), c => c);
    }

    public async Task DispatchAsync(string input)
    {
        var trigger = input.Trim().ToLower();

        if (!_commands.TryGetValue(trigger, out var command))
        {
            PrintColorMessage("Неизвестная команда. Введите 'help' или 'menu' для просмотра списка.", ConsoleColor.Red);
            return;
        }

        if (command.RequiresAuth && !_session.IsLoggedIn)
        {
            PrintColorMessage("Ошибка: Это действие доступно только авторизованным пользователям.", ConsoleColor.Yellow);
            return;
        }

        if (command.RequiresManager && !_session.HasManagerAccess)
        {
            PrintColorMessage("Ошибка доступа: Требуются права Менеджера или Администратора.", ConsoleColor.Red);
            return;
        }

        if (command.RequiresAdmin && !_session.IsAdmin)
        {
            PrintColorMessage("Ошибка доступа: Требуются права Администратора.", ConsoleColor.Red);
            return;
        }

        try
        {
            await command.ExecuteAsync();
        }
        catch (Exception ex)
        {
            PrintColorMessage($"Ошибка выполнения: {ex.Message}", ConsoleColor.Red);
        }
    }

    public IEnumerable<ICommand> GetAvailableCommands()
    {
        return _commands.Values
            .Where(c => (!c.RequiresAuth || _session.IsLoggedIn) && (!c.RequiresManager || _session.HasManagerAccess) && (!c.RequiresAdmin || _session.IsAdmin))
            .OrderBy(c => c.Trigger);
    }

    private void PrintColorMessage(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}