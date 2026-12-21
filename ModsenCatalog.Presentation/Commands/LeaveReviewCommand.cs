using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class LeaveReviewCommand : ICommand
{
    private readonly IReviewService _reviewService;
    private readonly UserSession _session;

    public string Trigger => "review-add";
    public string Description => "Оставить отзыв на товар (Customer и выше)";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public LeaveReviewCommand(IReviewService reviewService, UserSession session)
    {
        _reviewService = reviewService;
        _session = session;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- ОСТАВИТЬ ОТЗЫВ ---");

        Guid productId = ConsoleHelper.ReadGuid("Введите ID товара: ");
        int rating = ConsoleHelper.ReadRating("Оцените товар (от 1 до 5): ");
        string comment = ConsoleHelper.ReadRequiredString("Введите текст отзыва: ");

        var dto = new ReviewCreateDto(rating, comment, productId, _session.CurrentUser!.Id);

        await _reviewService.AddAsync(dto);

        ConsoleHelper.WriteSuccess("Отзыв успешно добавлен! Рейтинг товара обновлен.");
    }
}