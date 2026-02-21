using ECommerce.Core.Entities;
using ECommerce.Core.Enums;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.Infrastructure.Services
{
    public class ReviewService : IReviewRepo
    {
        private readonly AppDbContext _context;

        public ReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Review?> GetReviewAsync(int reviewId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Include(r => r.Product)
                .FirstOrDefaultAsync(r => r.Id == reviewId);
        }

        public async Task<Review?> GetUserReviewForProductAsync(string userId, int productId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);
        }

        public async Task<List<Review>> GetProductReviewsAsync(int productId, int pageNumber = 1, int pageSize = 10)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<Review>> GetUserReviewsAsync(string userId)
        {
            return await _context.Reviews
                .Include(r => r.Product)
                    .ThenInclude(p => p.Images)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> CreateReviewAsync(Review review)
        {
            // Check if user already reviewed this product
            var existing = await GetUserReviewForProductAsync(review.UserId, review.ProductId);
            if (existing != null)
                return false;

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateReviewAsync(Review review)
        {
            var existingReview = await _context.Reviews.FindAsync(review.Id);
            if (existingReview == null)
                return false;

            existingReview.Rating = review.Rating;
            existingReview.Comment = review.Comment;
            existingReview.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            var review = await _context.Reviews.FindAsync(reviewId);
            if (review == null)
                return false;

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CanUserReviewProductAsync(string userId, int productId)
        {
            // Check if user has purchased this product
            var hasPurchased = await _context.OrderItems
                .AnyAsync(oi => oi.Order.UserId == userId &&
                               oi.ProductId == productId &&
                               oi.Order.Status == OrderStatus.Delivered);

            if (!hasPurchased)
                return false;

            // Check if user hasn't already reviewed
            var hasReviewed = await _context.Reviews
                .AnyAsync(r => r.UserId == userId && r.ProductId == productId);

            return !hasReviewed;
        }

        public async Task<(double averageRating, int totalReviews)> GetProductRatingStatsAsync(int productId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.ProductId == productId)
                .ToListAsync();

            if (!reviews.Any())
                return (0, 0);

            var averageRating = reviews.Average(r => r.Rating);
            var totalReviews = reviews.Count;

            return (averageRating, totalReviews);
        }
    }
}
