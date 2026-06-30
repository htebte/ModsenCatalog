using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class CreateProductCommand : ICommand
{
    private readonly IProductService _productService;

    public string Trigger => "prod-create";
    public string Description => "Добавить новый товар (Менеджер/Админ)";
    public bool RequiresAuth => true;
    public bool RequiresManager => true;
    public bool RequiresAdmin => false;

    public CreateProductCommand(IProductService productService)
    {
        _productService = productService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- ДОБАВЛЕНИЕ ТОВАРА ---");

        string name = ConsoleHelper.ReadRequiredString("Введите название товара: ");
        string description = ConsoleHelper.ReadRequiredString("Введите описание товара: ");
        decimal price = ConsoleHelper.ReadDecimal("Введите цену товара (decimal): ");
        Guid categoryId = ConsoleHelper.ReadGuid("Введите ID категории для этого товара: ");

        var dto = new ProductCreateDto(name, description, price, categoryId);

        var result = await _productService.CreateAsync(dto);

        ConsoleHelper.WriteSuccess($"Товар '{result.Name}' успешно добавлен с ID: {result.Id}");
    }
}