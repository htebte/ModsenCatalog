using ModsenCatalog.Business.Services;

namespace ModsenCatalog.Presentation.Commands;

public class DeleteReviewCommand : ICommand
{
    private readonly IReviewService _reviewService;
    private readonly UserSession _session;

    public string Trigger => "review-delete";
    public string Description => "Удалить свой отзыв";
    public bool RequiresAuth => true;
    public bool RequiresManager => false;
    public bool RequiresAdmin => false;

    public DeleteReviewCommand(IReviewService reviewService, UserSession session)
    {
        _reviewService = reviewService;
        _session = session;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("\n--- УДАЛЕНИЕ ОТЗЫВА ---");

        Guid reviewId = ConsoleHelper.ReadGuid("Введите ID отзыва для удаления: ");

        Console.Write("Вы уверены, что хотите удалить этот отзыв? (y/n): ");
        string? confirm = Console.ReadLine()?.Trim().ToLower();

        if (confirm != "y")
        {
            ConsoleHelper.WriteInfo("Удаление отменено.");
            return;
        }

        await _reviewService.DeleteAsync(reviewId, _session.CurrentUser!.Id);

        ConsoleHelper.WriteSuccess("Отзыв успешно удален. Рейтинг товара пересчитан.");
    }
}