using ModsenCatalog.Business.Dtos;

namespace ModsenCatalog.Business.Services;

public interface ICategoryService
{
    Task<CategoryDto> CreateAsync(CategoryCreateDto dto);
    Task<CategoryDto> UpdateAsync(Guid id, CategoryCreateDto dto);
    Task DeleteAsync(Guid id);
    Task<IEnumerable<CategoryDto>> GetAllAsync();
}