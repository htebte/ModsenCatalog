using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class DeleteCategoryCommand : ICommand
{
    private readonly ICategoryService _categoryService;

    public string Trigger => "cat-delete";
    public string Description => "Удалить категорию (Менеджер/Админ)";
    public bool RequiresAuth => true;
    public bool RequiresManager => true;
    public bool RequiresAdmin => false;

    public DeleteCategoryCommand(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- УДАЛЕНИЕ КАТЕГОРИИ ---");

        Guid id = ConsoleHelper.ReadGuid("Введите ID категории для удаления: ");

        ConsoleHelper.WriteWarning("Внимание: Удаление возможно только если в категории нет товаров.");
        Console.Write("Вы уверены, что хотите удалить эту категорию? (y/n): ");

        string? confirmation = Console.ReadLine()?.Trim().ToLower();

        if (confirmation != "y")
        {
            ConsoleHelper.WriteInfo("Удаление отменено.");
            return;
        }

        await _categoryService.DeleteAsync(id);

        ConsoleHelper.WriteSuccess("Запрос на удаление успешно обработан.");
    }
}