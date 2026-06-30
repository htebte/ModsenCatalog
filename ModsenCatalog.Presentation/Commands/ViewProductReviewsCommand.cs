using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class ViewProductReviewsCommand : ICommand
{
    private readonly IReviewService _reviewService;

    public string Trigger => "reviews";
    public string Description => "Просмотреть отзывы на товар (Пагинация)";
    public bool RequiresAuth => false;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public ViewProductReviewsCommand(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    public async Task ExecuteAsync()
    {
        Guid productId = ConsoleHelper.ReadGuid("Введите ID товара для просмотра отзывов: ");

        int pageNumber = 1;
        int pageSize = 2;

        while (true)
        {
            var result = await _reviewService.GetPagedByProductIdAsync(productId, pageNumber, pageSize);

            int totalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize);

            if (totalPages == 0)
            {
                totalPages = 1;
            }

            Console.WriteLine($"\n--- ОТЗЫВЫ О ТОВАРЕ (Страница {pageNumber} из {totalPages}, всего: {result.TotalCount}) ---");

            if (!result.Items.Any())
            {
                Console.WriteLine("У этого товара пока нет отзывов.");
                break;
            }

            foreach (var r in result.Items)
            {
                Console.WriteLine($"ID:      {r.Id}");
                Console.WriteLine($"Автор ID:{r.UserId}");
                Console.WriteLine($"Оценка:  {new string('★', r.Rating)}{new string('☆', 5 - r.Rating)} ({r.Rating}/5)");
                Console.WriteLine($"Отзыв:   {r.Comment}");
                Console.WriteLine($"Дата:    {r.CreatedAt}");
                Console.WriteLine(new string('-', 40));
            }

            if (totalPages == 1)
            {
                break;
            }

            Console.Write("Навигация: [n] След. страница, [p] Пред. страница, [q] Выход в меню: ");
            string? choice = Console.ReadLine()?.Trim().ToLower();

            if (choice == "n" && pageNumber < totalPages)
            {
                pageNumber++;
            }
            else if (choice == "p" && pageNumber > 1)
            {
                pageNumber--;
            }
            else if (choice == "q")
            {
                break;
            }
        }
    }
}