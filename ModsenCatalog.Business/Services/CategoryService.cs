using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Events;
using ModsenCatalog.DataAccess;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Business.Services;

public class CategoryService : ICategoryService
{
    private readonly CatalogDbContext _context;
    private readonly IMapper _mapper;
    private readonly EventPublisher _publisher;

    public CategoryService(CatalogDbContext context, IMapper mapper, EventPublisher publisher)
    {
        _context = context;
        _mapper = mapper;
        _publisher = publisher;
    }

    public async Task<CategoryDto> CreateAsync(CategoryCreateDto dto)
    {
        if (await _context.Categories.AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower()))
        {
            throw new Exception($"Категория с названием '{dto.Name}' уже существует.");
        }

        var category = _mapper.Map<Category>(dto);

        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, CategoryCreateDto dto)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            throw new Exception("Категория не найдена.");
        }

        if (category.Name != dto.Name && await _context.Categories.AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower()))
        {
            throw new Exception($"Название категории '{dto.Name}' уже занято.");
        }

        _mapper.Map(dto, category);

        await _context.SaveChangesAsync();

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            throw new Exception("Категория не найдена.");
        }

        if (await _context.Products.AnyAsync(p => p.CategoryId == id))
        {
            throw new Exception("Нельзя удалить категорию, так как в ней содержатся товары.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        _publisher.PublishCategoryDeleted(category.Name);
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        return _mapper.Map<IEnumerable<CategoryDto>>(categories);
    }
}
