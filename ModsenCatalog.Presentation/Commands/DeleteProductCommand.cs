using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class DeleteProductCommand : ICommand
{
    private readonly IProductService _productService;

    public string Trigger => "prod-delete";
    public string Description => "Удалить товар (Менеджер/Админ)";
    public bool RequiresAuth => true;
    public bool RequiresManager => true;
    public bool RequiresAdmin => false;

    public DeleteProductCommand(IProductService productService)
    {
        _productService = productService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- УДАЛЕНИЕ ТОВАРА ---");

        Guid id = ConsoleHelper.ReadGuid("Введите ID товара для удаления: ");

        Console.Write("Вы уверены, что хотите удалить этот товар? (y/n): ");
        string? confirm = Console.ReadLine()?.Trim().ToLower();

        if (confirm != "y")
        {
            ConsoleHelper.WriteInfo("Удаление отменено.");
            return;
        }

        await _productService.DeleteAsync(id);

        ConsoleHelper.WriteSuccess("Товар успешно переведен в статус 'Удален'.");
    }
}