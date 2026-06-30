namespace ModsenCatalog.Business.Dtos
{
    public record ProductDto(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        double AverageRating,
        Guid CategoryId,
        string CategoryName,
        DateTime CreatedAt
    );
}
