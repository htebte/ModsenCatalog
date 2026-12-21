namespace ModsenCatalog.Business.Dtos
{
    public record ReviewUpdateDto(
        int Rating,
        string Comment
    );
}
