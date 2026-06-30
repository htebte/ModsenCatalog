using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Business.Dtos
{
    public record UserDto(
        Guid Id,
        string Username,
        string Email,
        UserRole Role,
        DateTime CreatedAt
    );
}
