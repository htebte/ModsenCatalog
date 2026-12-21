using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class UpdateProductCommand : ICommand
{
    private readonly IProductService _productService;

    public string Trigger => "prod-edit";
    public string Description => "Редактировать товар (Менеджер/Админ)";
    public bool RequiresAuth => true;
    public bool RequiresManager => true;
    public bool RequiresAdmin => false;

    public UpdateProductCommand(IProductService productService)
    {
        _productService = productService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- РЕДАКТИРОВАНИЕ ТОВАРА ---");

        Guid id = ConsoleHelper.ReadGuid("Введите ID товара для редактирования: ");
        string name = ConsoleHelper.ReadRequiredString("Введите новое название товара: ");
        string description = ConsoleHelper.ReadRequiredString("Введите новое описание: ");
        decimal price = ConsoleHelper.ReadDecimal("Введите новую цену: ");
        Guid categoryId = ConsoleHelper.ReadGuid("Введите новый ID категории: ");

        var dto = new ProductCreateDto(name, description, price, categoryId);

        await _productService.UpdateAsync(id, dto);

        ConsoleHelper.WriteSuccess("Товар успешно обновлен.");
    }
}