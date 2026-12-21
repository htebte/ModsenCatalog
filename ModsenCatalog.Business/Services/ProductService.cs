using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Events;
using ModsenCatalog.DataAccess;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Business.Services;

public class ProductService : IProductService
{
    private readonly CatalogDbContext _context;
    private readonly IMapper _mapper;
    private readonly EventPublisher _publisher;

    public ProductService(CatalogDbContext context, IMapper mapper, EventPublisher publisher)
    {
        _context = context;
        _mapper = mapper;
        _publisher = publisher;
    }

    public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
    {
        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
        {
            throw new Exception("Указанная категория не существует.");
        }    

        var product = _mapper.Map<Product>(dto);

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, ProductCreateDto dto)
    {
        var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            throw new Exception("Товар не найден.");
        }

        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
        {
            throw new Exception("Указанная категория не существует.");
        }

        if (product.Price != dto.Price)
        {
            var priceHistory = new ProductPriceHistory
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                OldPrice = product.Price,
                NewPrice = dto.Price,
                ChangeDate = DateTime.UtcNow
            };

            await _context.PriceHistories.AddAsync(priceHistory);

            _publisher.PublishPriceChanged(product.Name, product.Price, dto.Price);
        }

        _mapper.Map(dto, product);

        await _context.SaveChangesAsync();

        var updatedProduct = await _context.Products.Include(p => p.Category).FirstAsync(p => p.Id == id);

        return _mapper.Map<ProductDto>(updatedProduct);
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            throw new Exception("Товар не найден.");
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        _publisher.PublishProductDeleted(product.Name);
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<PaginatedResult<ProductDto>> GetPagedAsync(ProductQueryParams queryParams)
    {
        var query = _context.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.SearchName))
        {
            query = query.Where(p => EF.Functions.ILike(p.Name, $"%{queryParams.SearchName}%"));
        }

        if (queryParams.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == queryParams.CategoryId.Value);
        }

        if (queryParams.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= queryParams.MinPrice.Value);
        }

        if (queryParams.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= queryParams.MaxPrice.Value);
        }

        if (queryParams.MinRating.HasValue)
        {
            query = query.Where(p => p.AverageRating >= queryParams.MinRating.Value);
        }

        query = queryParams.SortBy?.ToLower() switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "rating" => query.OrderByDescending(p => p.AverageRating),
            "date" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        int totalCount = await query.CountAsync();

        var items = await query
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync();

        var dtos = _mapper.Map<IEnumerable<ProductDto>>(items);

        return new PaginatedResult<ProductDto>(dtos, totalCount, queryParams.PageNumber, queryParams.PageSize);
    }
}