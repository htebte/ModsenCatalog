namespace ModsenCatalog.Business.Events.Models
{
    public record PriceChangedEvent(string ProductName, decimal OldPrice, decimal NewPrice);

}
