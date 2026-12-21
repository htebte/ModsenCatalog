namespace ModsenCatalog.Business.Dtos
{
    public record ProductQueryParams(
        string? SearchName = null,
        Guid? CategoryId = null,
        decimal? MinPrice = null,
        decimal? MaxPrice = null,
        double? MinRating = null,
        string? SortBy = "date", // "price_asc", "price_desc", "date", "rating"
        int PageNumber = 1,
        int PageSize = 5
    );
}
