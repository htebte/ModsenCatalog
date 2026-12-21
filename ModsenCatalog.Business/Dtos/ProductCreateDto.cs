namespace ModsenCatalog.Business.Dtos
{
    public record ProductCreateDto(
        string Name,
        string Description,
        decimal Price,
        Guid CategoryId
    );
}
