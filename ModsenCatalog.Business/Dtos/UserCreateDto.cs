using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Business.Dtos
{
    public record UserCreateDto(
        string Username,
        string Email,
        string Password,
        UserRole Role
    );
}
