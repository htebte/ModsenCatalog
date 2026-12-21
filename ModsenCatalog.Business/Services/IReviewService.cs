using ModsenCatalog.Business.Dtos;

namespace ModsenCatalog.Business.Services
{
    public interface IReviewService
    {
        Task<ReviewDto> AddAsync(ReviewCreateDto dto);
        Task<ReviewDto> UpdateAsync(Guid reviewId, Guid userId, ReviewUpdateDto dto);
        Task DeleteAsync(Guid reviewId, Guid userId);
        Task<PaginatedResult<ReviewDto>> GetPagedByProductIdAsync(Guid productId, int pageNumber, int pageSize);
    }
}
