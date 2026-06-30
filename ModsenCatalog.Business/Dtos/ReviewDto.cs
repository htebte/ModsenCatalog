namespace ModsenCatalog.Business.Dtos
{
    public record ReviewDto(
        Guid Id,
        int Rating,
        string Comment,
        Guid UserId,
        string Username,
        Guid ProductId,
        DateTime CreatedAt
    );
}
