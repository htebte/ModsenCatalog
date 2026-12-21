using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class ViewCategoriesCommand : ICommand
{
    private readonly ICategoryService _categoryService;

    public string Trigger => "cat-list";
    public string Description => "Просмотреть все категории товаров";
    public bool RequiresAuth => false;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public ViewCategoriesCommand(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- СПИСОК КАТЕГОРИЙ ---");
        var categories = await _categoryService.GetAllAsync();

        if (!categories.Any())
        {
            Console.WriteLine("Категорий пока нет.");
            return;
        }

        foreach (var category in categories)
        {
            Console.WriteLine($"ID: {category.Id}");
            Console.WriteLine($"Название: {category.Name}");
            Console.WriteLine($"Описание: {category.Description}");
            Console.WriteLine(new string('-', 30));
        }
    }
}