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

    private void Publish<TEvent>(Action<TEvent>? eventHandler, TEvent eventData)
    {
        eventHandler?.Invoke(eventData);
    }

    public void PublishPriceChanged(string name, decimal oldPrice, decimal newPrice)
    {
        var priceChangedEvent = new PriceChangedEvent(name, oldPrice, newPrice);
        Publish(PriceChanged, priceChangedEvent);
    }

    public void PublishProductDeleted(string name)
    {
        var productDeletedEvent = new ProductDeletedEvent(name);
        Publish(ProductDeleted, productDeletedEvent);
    }

    public void PublishReviewAdded()
    {
        var reviewEvent = new ReviewEvent("Спасибо за отзыв!");
        Publish(ReviewAdded, reviewEvent);
    }

    public void PublishReviewDeleted()
    {
        var reviewEvent = new ReviewEvent("Ваш отзыв удален");
        Publish(ReviewDeleted, reviewEvent);
    }

    public void PublishUserRoleChanged(string username, string oldRole, string newRole)
    {
        var userRoleChangedEvent = new UserRoleChangedEvent(username, oldRole, newRole);
        Publish(UserRoleChanged, userRoleChangedEvent);
    }

    public void PublishUserLoggedIn(string username)
    {
        var userLoggedInEvent = new UserLoggedInEvent(username);
        Publish(UserLoggedIn, userLoggedInEvent);
    }

    public void PublishCategoryDeleted(string name)
    {
        var categoryDeletedEvent = new CategoryDeletedEvent(name);
        Publish(CategoryDeleted, categoryDeletedEvent);
    }
}