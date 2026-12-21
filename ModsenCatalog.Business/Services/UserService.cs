using AutoMapper;
using BC = BCrypt.Net.BCrypt;
using Microsoft.EntityFrameworkCore;
using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Events;
using ModsenCatalog.DataAccess;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Business.Services;

public class UserService : IUserService
{
    private readonly CatalogDbContext _context;
    private readonly IMapper _mapper;
    private readonly EventPublisher _publisher;

    public UserService(CatalogDbContext context, IMapper mapper, EventPublisher publisher)
    {
        _context = context;
        _mapper = mapper;
        _publisher = publisher;
    }

    public async Task<UserDto?> AuthenticateAsync(string username, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            return null;
        }

        if (!BC.Verify(password, user.PasswordHash))
        {
            return null;
        }

        _publisher.PublishUserLoggedIn(user.Username);

        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> CreateAsync(UserCreateDto dto)
    {
        if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
        {
            throw new Exception($"Пользователь с именем '{dto.Username}' уже существует.");
        }

        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
        {
            throw new Exception($"Пользователь с почтой '{dto.Email}' уже существует.");
        }

        var user = _mapper.Map<User>(dto);

        user.PasswordHash = BC.HashPassword(dto.Password);

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> UpdateAsync(Guid id, UserCreateDto dto)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            throw new Exception("Пользователь не найден.");
        }

        if (user.Username != dto.Username && await _context.Users.AnyAsync(u => u.Username == dto.Username))
        {
            throw new Exception($"Имя '{dto.Username}' уже занято.");
        }

        user.Username = dto.Username;
        user.Email = dto.Email;
        user.Role = dto.Role;

        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            user.PasswordHash = BC.HashPassword(dto.Password);
        }

        await _context.SaveChangesAsync();
        return _mapper.Map<UserDto>(user);
    }

    public async Task DeleteAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            throw new Exception("Пользователь не найден.");
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _context.Users
            .OrderBy(u => u.Username)
            .ToListAsync();

        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto> ChangeRoleAsync(Guid id, UserRole newRole)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            throw new Exception("Пользователь не найден.");
        }

        string oldRole = user.Role.ToString();
        user.Role = newRole;

        await _context.SaveChangesAsync();

        _publisher.PublishUserRoleChanged(user.Username, oldRole, newRole.ToString());

        return _mapper.Map<UserDto>(user);
    }
}