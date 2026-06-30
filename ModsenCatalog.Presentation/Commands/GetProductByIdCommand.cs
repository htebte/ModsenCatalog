using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class GetProductByIdCommand : ICommand
{
    private readonly IProductService _productService;

    public string Trigger => "prod-get";
    public string Description => "Просмотреть товар по его ID";
    public bool RequiresAuth => false;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public GetProductByIdCommand(IProductService productService)
    {
        _productService = productService;
    }

    public async Task ExecuteAsync()
    {
        Guid id = ConsoleHelper.ReadGuid("Введите ID товара: ");

        var prod = await _productService.GetByIdAsync(id);

        if (prod == null)
        {
            ConsoleHelper.WriteWarning("Товар не найден или был удален.");
            return;
        }

        Console.WriteLine($"\n=== ТОВАР: {prod.Name} ===");
        Console.WriteLine($"ID:          {prod.Id}");
        Console.WriteLine($"Цена:        {prod.Price} BYN");
        Console.WriteLine($"Рейтинг:     {prod.AverageRating:F1} / 5.0");
        Console.WriteLine($"Категория ID:{prod.CategoryId}");
        Console.WriteLine($"Описание:    {prod.Description}");
        Console.WriteLine($"Добавлен:    {prod.CreatedAt}");
        Console.WriteLine("============================\n");
    }
}