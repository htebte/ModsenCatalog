namespace ModsenCatalog.Business.Dtos
{
    public record ReviewCreateDto(
        int Rating,
        string Comment,
        Guid ProductId,
        Guid UserId
    );
}