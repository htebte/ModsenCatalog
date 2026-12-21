namespace ModsenCatalog.Presentation.Commands;

public interface ICommand
{
    string Trigger { get; }
    string Description { get; }
    bool RequiresAuth { get; }
    bool RequiresAdmin { get; }
    bool RequiresManager { get; }

    Task ExecuteAsync();
}