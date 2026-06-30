using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ModsenCatalog.Business.Dtos;
using ModsenCatalog.Business.Events;
using ModsenCatalog.DataAccess;
using ModsenCatalog.DataAccess.Entities;

namespace ModsenCatalog.Business.Services;

public class ReviewService : IReviewService
{
    private readonly CatalogDbContext _context;
    private readonly IMapper _mapper;
    private readonly EventPublisher _publisher;

    public ReviewService(CatalogDbContext context, IMapper mapper, EventPublisher publisher)
    {
        _context = context;
        _mapper = mapper;
        _publisher = publisher;
    }

    public async Task<ReviewDto> AddAsync(ReviewCreateDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
        {
            throw new ArgumentException("Оценка должна быть в диапазоне от 1 до 5.");
        }

        var product = await _context.Products.FindAsync(dto.ProductId);

        if (product == null)
        {
            throw new Exception("Товар не найден.");
        }

        bool alreadyReviewed = await _context.Reviews
            .AnyAsync(r => r.ProductId == dto.ProductId && r.UserId == dto.UserId);

        if (alreadyReviewed)
        {
            throw new Exception("Вы уже оставили отзыв на этот товар. Вы можете только отредактировать его.");
        }

        var review = _mapper.Map<Review>(dto);

        await _context.Reviews.AddAsync(review);
        await _context.SaveChangesAsync();

        await UpdateProductAverageRatingAsync(dto.ProductId);

        var savedReview = await _context.Reviews
            .Include(r => r.User)
            .FirstAsync(r => r.Id == review.Id);

        _publisher.PublishReviewAdded();

        return _mapper.Map<ReviewDto>(savedReview);
    }

    public async Task<ReviewDto> UpdateAsync(Guid reviewId, Guid userId, ReviewUpdateDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
        {
            throw new ArgumentException("Оценка должна быть в диапазоне от 1 до 5.");
        }

        var review = await _context.Reviews
            .Include(r => r.Product)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == reviewId);

        if (review == null)
        {
            throw new Exception("Отзыв не найден.");
        }

        if (review.UserId != userId)
        {
            throw new Exception("У вас нет прав на редактирование этого отзыва.");
        }

        _mapper.Map(dto, review);

        await _context.SaveChangesAsync();

        await UpdateProductAverageRatingAsync(review.ProductId);

        return _mapper.Map<ReviewDto>(review);
    }

    public async Task DeleteAsync(Guid reviewId, Guid userId)
    {
        var review = await _context.Reviews.FindAsync(reviewId);
        if (review == null)
        {
            throw new Exception("Отзыв не найден.");
        }

        if (review.UserId != userId)
        {
            throw new Exception("У вас нет прав на удаление этого отзыва.");
        }

        Guid productId = review.ProductId;

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        await UpdateProductAverageRatingAsync(productId);
    }

    public async Task<PaginatedResult<ReviewDto>> GetPagedByProductIdAsync(Guid productId, int pageNumber, int pageSize)
    {
        var query = _context.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.CreatedAt);

        int totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = _mapper.Map<IEnumerable<ReviewDto>>(items);

        return new PaginatedResult<ReviewDto>(dtos, totalCount, pageNumber, pageSize);
    }

    private async Task UpdateProductAverageRatingAsync(Guid productId)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
        {
            return;
        }

        var average = await _context.Reviews
            .Where(r => r.ProductId == productId)
            .Select(r => (double?)r.Rating)
            .AverageAsync();

        product.AverageRating = average.HasValue ? Math.Round(average.Value, 1) : 0.0;

        await _context.SaveChangesAsync();
    }
}