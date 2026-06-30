using ModsenCatalog.Business.Dtos;

namespace ModsenCatalog.Business.Services
{
    public interface IProductService
    {
        Task<ProductDto> CreateAsync(ProductCreateDto dto);
        Task<ProductDto> UpdateAsync(Guid id, ProductCreateDto dto);
        Task DeleteAsync(Guid id);
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<PaginatedResult<ProductDto>> GetPagedAsync(ProductQueryParams queryParams);
    }
}
