using ModsenCatalog.Business.Events.Models;

namespace ModsenCatalog.Business.Events;

public class EventPublisher
{
    public event Action<PriceChangedEvent>? PriceChanged;
    public event Action<ProductDeletedEvent>? ProductDeleted;
    public event Action<ReviewEvent>? ReviewAdded;
    public event Action<ReviewEvent>? ReviewDeleted;
    public event Action<UserRoleChangedEvent>? UserRoleChanged;
    public event Action<UserLoggedInEvent>? UserLoggedIn;
    public event Action<CategoryDeletedEvent>? CategoryDeleted;

    public void PublishPriceChanged(string name, decimal oldPrice, decimal newPrice)
    {
        var priceChangedEvent = new PriceChangedEvent(name, oldPrice, newPrice);
        PriceChanged?.Invoke(priceChangedEvent);
    }

    public void PublishProductDeleted(string name)
    {
        var productDeletedEvent = new ProductDeletedEvent(name);
        ProductDeleted?.Invoke(productDeletedEvent);
    }

    public void PublishReviewAdded()
    {
        var reviewEvent = new ReviewEvent("Спасибо за отзыв!");
        ReviewAdded?.Invoke(reviewEvent);
    }

    public void PublishReviewDeleted()
    {
        var reviewEvent = new ReviewEvent("Ваш отзыв удален");
        ReviewDeleted?.Invoke(reviewEvent);
    }

    public void PublishUserRoleChanged(string username, string oldRole, string newRole)
    {
        var userRoleChangedEvent = new UserRoleChangedEvent(username, oldRole, newRole);
        UserRoleChanged?.Invoke(userRoleChangedEvent);
    }

    public void PublishUserLoggedIn(string username)
    {
        var userLoggedInEvent = new UserLoggedInEvent(username);
        UserLoggedIn?.Invoke(userLoggedInEvent);
    }

    public void PublishCategoryDeleted(string name)
    {
        var categoryDeletedEvent = new CategoryDeletedEvent(name);
        CategoryDeleted?.Invoke(categoryDeletedEvent);
    }
}