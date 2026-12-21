using ModsenCatalog.Business.Dtos;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Business.Services;

public interface IUserService
{
    Task<UserDto?> AuthenticateAsync(string username, string password);
    Task<UserDto> CreateAsync(UserCreateDto dto);
    Task<UserDto> UpdateAsync(Guid id, UserCreateDto dto);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<UserDto> ChangeRoleAsync(Guid id, UserRole newRole);
}
