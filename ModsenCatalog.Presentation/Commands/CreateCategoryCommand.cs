using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class CreateCategoryCommand : ICommand
{
    private readonly ICategoryService _categoryService;

    public string Trigger => "cat-create";
    public string Description => "Создать новую категорию (Менеджер/Админ)";
    public bool RequiresAuth => true;
    public bool RequiresManager => true;
    public bool RequiresAdmin => false;

    public CreateCategoryCommand(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- СОЗДАНИЕ КАТЕГОРИИ ---");

        string name = ConsoleHelper.ReadRequiredString("Введите уникальное название категории: ");
        string description = ConsoleHelper.ReadRequiredString("Введите описание категории: ");

        var dto = new CategoryCreateDto(name, description);

        var result = await _categoryService.CreateAsync(dto);

        ConsoleHelper.WriteSuccess($"Категория '{result.Name}' успешно создана с ID: {result.Id}");
    }
}