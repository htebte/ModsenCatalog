using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class UpdateCategoryCommand : ICommand
{
    private readonly ICategoryService _categoryService;

    public string Trigger => "cat-edit";
    public string Description => "Редактировать категорию (Менеджер/Админ)";
    public bool RequiresAuth => true;
    public bool RequiresManager => true;
    public bool RequiresAdmin => false;

    public UpdateCategoryCommand(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- РЕДАКТИРОВАНИЕ КАТЕГОРИИ ---");

        Guid id = ConsoleHelper.ReadGuid("Введите ID категории, которую нужно изменить: ");
        string newName = ConsoleHelper.ReadRequiredString("Введите новое название категории: ");
        string newDescription = ConsoleHelper.ReadRequiredString("Введите новое описание категории: ");

        var dto = new CategoryCreateDto(newName, newDescription);

        var result = await _categoryService.UpdateAsync(id, dto);

        ConsoleHelper.WriteSuccess($"Категория с ID {result.Id} успешно обновлена.");
    }
}