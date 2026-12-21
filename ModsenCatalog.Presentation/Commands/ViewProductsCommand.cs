using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class ViewProductsCommand : ICommand
{
    private readonly IProductService _productService;

    public string Trigger => "catalog";
    public string Description => "Открыть каталог товаров (Поиск, Фильтры, Пагинация)";
    public bool RequiresAuth => false;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public ViewProductsCommand(IProductService productService)
    {
        _productService = productService;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- НАСТРОЙКА ФИЛЬТРОВ КАТАЛОГА (Enter чтобы пропустить) ---");

        Console.Write("Поиск по названию (регистронезависимый): ");
        string? search = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(search))
        {
            search = null;
        } 
            
        Console.Write("Фильтр по ID категории (Guid): ");
        Guid? categoryId = null;
        if (Guid.TryParse(Console.ReadLine(), out var catId))
        {
            categoryId = catId;
        }

        Console.Write("Минимальная цена: ");
        decimal? minPrice = null;
        if (decimal.TryParse(Console.ReadLine(), out var minP))
        {
            minPrice = minP;
        }

        Console.Write("Максимальная цена: ");
        decimal? maxPrice = null;
        if (decimal.TryParse(Console.ReadLine(), out var maxP))
        {
            maxPrice = maxP;
        }

        Console.Write("Минимальный рейтинг (1-5): ");
        double? minRating = null;
        if (double.TryParse(Console.ReadLine(), out var minR))
        {
            minRating = minR;
        }

        Console.WriteLine("\nДоступные сортировки: price_asc, price_desc, date, rating");
        Console.Write("Введите тип сортировки (по умолчанию - date): ");
        string? sortBy = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(sortBy))
        {
            sortBy = "date";
        }

        int pageNumber = 1;
        int pageSize = 5;

        while (true)
        {
            var queryParams = new ProductQueryParams(
                SearchName: search,
                CategoryId: categoryId,
                MinPrice: minPrice,
                MaxPrice: maxPrice,
                MinRating: minRating,
                SortBy: sortBy,
                PageNumber: pageNumber,
                PageSize: pageSize
            );

            var result = await _productService.GetPagedAsync(queryParams);

            int totalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize);

            if (totalPages == 0)
            {
                totalPages = 1;
            }

            Console.WriteLine($"\n--- СТРАНИЦА {result.PageNumber} из {totalPages} (Всего товаров: {result.TotalCount}) ---");

            if (!result.Items.Any())
            {
                Console.WriteLine("Товары не найдены.");
            }
            else
            {
                foreach (var p in result.Items)
                {
                    Console.WriteLine($"[{p.Id.ToString()[..8]}...] {p.Name.PadRight(20)} | Цена: {p.Price} | Рейтинг: {p.AverageRating:F1}");
                }
            }
            Console.WriteLine(new string('-', 50));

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