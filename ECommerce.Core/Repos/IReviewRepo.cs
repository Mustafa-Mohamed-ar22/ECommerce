using ECommerce.Core.Entities;

namespace ECommerce.Core.Repos
{
    public interface IReviewRepo
    {
        Task<Review?> GetReviewAsync(int reviewId);
        Task<Review?> GetUserReviewForProductAsync(string userId, int productId);
        Task<List<Review>> GetProductReviewsAsync(int productId, int pageNumber = 1, int pageSize = 10);
        Task<List<Review>> GetUserReviewsAsync(string userId);
        Task<bool> CreateReviewAsync(Review review);
        Task<bool> UpdateReviewAsync(Review review);
        Task<bool> DeleteReviewAsync(int reviewId);
        Task<bool> CanUserReviewProductAsync(string userId, int productId);
        Task<(double averageRating, int totalReviews)> GetProductRatingStatsAsync(int productId);
    }
}