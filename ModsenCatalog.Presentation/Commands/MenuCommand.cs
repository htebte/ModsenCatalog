namespace ModsenCatalog.Presentation.Commands;

public class MenuCommand : ICommand
{
    private readonly Lazy<CommandDispatcher> _dispatcher;

    public string Trigger => "menu";
    public string Description => "Показать доступное меню";
    public bool RequiresAuth => false;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public MenuCommand(Lazy<CommandDispatcher> dispatcher)
    {
        _dispatcher = dispatcher;
    }

    public Task ExecuteAsync()
    {
        Console.WriteLine("\n--- ДОСТУПНЫЕ КОМАНДЫ ---");

        foreach (var cmd in _dispatcher.Value.GetAvailableCommands())
        {
            Console.WriteLine($"{cmd.Trigger.PadRight(10)} - {cmd.Description}");
        }

        Console.WriteLine("-------------------------\n");

        return Task.CompletedTask;
    }
}