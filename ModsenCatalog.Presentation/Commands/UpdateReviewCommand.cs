using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class UpdateReviewCommand : ICommand
{
    private readonly IReviewService _reviewService;
    private readonly UserSession _session;

    public string Trigger => "review-edit";
    public string Description => "Редактировать свой отзыв (Customer и выше)";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public UpdateReviewCommand(IReviewService reviewService, UserSession session)
    {
        _reviewService = reviewService;
        _session = session;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- РЕДАКТИРОВАНИЕ ОТЗЫВА ---");

        Guid reviewId = ConsoleHelper.ReadGuid("Введите ID отзыва: ");
        int rating = ConsoleHelper.ReadRating("Оцените товар (от 1 до 5): ");
        string comment = ConsoleHelper.ReadRequiredString("Введите новый текст отзыва: ");

        var dto = new ReviewUpdateDto(rating, comment);

        await _reviewService.UpdateAsync(reviewId, _session.CurrentUser!.Id, dto);

        ConsoleHelper.WriteSuccess("Отзыв успешно изменен. Средний рейтинг товара пересчитан.");
    }
}