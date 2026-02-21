using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.MVC.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IReviewRepo reviewService;
        private readonly IProductRepo productService;
        private readonly ILogger<ReviewController> logger;
        private readonly UserManager<ApplicationUser> userManager;

        public ReviewController(
            IReviewRepo reviewService,
            IProductRepo productService,
            ILogger<ReviewController> logger,
            UserManager<ApplicationUser> userManager)
        {
            this.reviewService = reviewService;
            this.productService = productService;
            this.logger = logger;
            this.userManager = userManager;
        }

        private async Task<string?> GetCurrentUserIdAsync()
        {
            if (User.Identity?.IsAuthenticated != true)
                return null;

            var user = await userManager.GetUserAsync(User);
            return user?.Id;
        }

        [HttpGet]
        public async Task<IActionResult> ProductReviews(int id, int page = 1)
        {
            try
            {
                var product = await productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                var reviews = await reviewService.GetProductReviewsAsync(id, page, 10);
                var stats = await reviewService.GetProductRatingStatsAsync(id);

                var userId = await GetCurrentUserIdAsync();
                bool canReview = false;
                bool hasReviewed = false;

                if (userId != null)
                {
                    canReview = await reviewService.CanUserReviewProductAsync(userId, id);
                    hasReviewed = await reviewService.GetUserReviewForProductAsync(userId, id) != null;
                }

                var viewModel = new ProductReviewsVM
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    AverageRating = stats.averageRating,
                    TotalReviews = stats.totalReviews,
                    CanUserReview = canReview,
                    HasUserReviewed = hasReviewed,
                    Reviews = reviews.Select(r => new ReviewVM
                    {
                        Id = r.Id,
                        ProductId = r.ProductId,
                        ProductName = product.Name,
                        UserName = r.User.FullName ?? r.User.UserName,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt,
                        IsVerifiedPurchase = r.IsVerifiedPurchase
                    }).ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading product reviews");
                TempData["Error"] = "Error loading reviews. Please try again.";
                return RedirectToAction("Details", "Product", new { id });
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create(int productId)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (userId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var product = await productService.GetProductByIdAsync(productId);
                if (product == null)
                {
                    return NotFound();
                }

                // Check if user can review
                var canReview = await reviewService.CanUserReviewProductAsync(userId, productId);
                if (!canReview)
                {
                    TempData["Error"] = "You can only review products you have purchased and received And you can review Only one time.";
                    return RedirectToAction("Details", "Product", new { id = productId });
                }

                var viewModel = new CreateReviewVM
                {
                    ProductId = productId
                };

                ViewBag.ProductName = product.Name;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading review form");
                TempData["Error"] = "Error loading review form. Please try again.";
                return RedirectToAction("Details", "Product", new { id = productId });
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReviewVM model)
        {
            if (!ModelState.IsValid)
            {
                var product = await productService.GetProductByIdAsync(model.ProductId);
                ViewBag.ProductName = product?.Name;
                return View(model);
            }

            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (userId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var canReview = await reviewService.CanUserReviewProductAsync(userId, model.ProductId);
                if (!canReview)
                {
                    TempData["Error"] = "You can only review products you have purchased and received.";
                    return RedirectToAction("Details", "Product", new { id = model.ProductId });
                }

                var review = new Review
                {
                    ProductId = model.ProductId,
                    UserId = userId,
                    Rating = model.Rating,
                    Comment = model.Comment,
                    IsVerifiedPurchase = true,
                    CreatedAt = DateTime.UtcNow
                };

                var success = await reviewService.CreateReviewAsync(review);

                if (success)
                {
                    TempData["Success"] = "Review submitted successfully. Thank you for your feedback!";
                    return RedirectToAction("Details", "Product", new { id = model.ProductId });
                }
                else
                {
                    ModelState.AddModelError("", "You have already reviewed this product.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating review");
                ModelState.AddModelError("", "Error submitting review. Please try again.");
            }

            var productData = await productService.GetProductByIdAsync(model.ProductId);
            ViewBag.ProductName = productData?.Name;
            return View(model);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (userId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var review = await reviewService.GetReviewAsync(id);
                if (review == null)
                {
                    return NotFound();
                }

                // Verify ownership
                if (review.UserId != userId)
                {
                    return Forbid();
                }

                var viewModel = new CreateReviewVM
                {
                    ProductId = review.ProductId,
                    Rating = review.Rating,
                    Comment = review.Comment
                };

                ViewBag.ProductName = review.Product.Name;
                ViewBag.ReviewId = review.Id;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading review for edit");
                TempData["Error"] = "Error loading review. Please try again.";
                return RedirectToAction("MyReviews");
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateReviewVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReviewId = id;
                var product = await productService.GetProductByIdAsync(model.ProductId);
                ViewBag.ProductName = product?.Name;
                return View(model);
            }

            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (userId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var review = await reviewService.GetReviewAsync(id);
                if (review == null)
                {
                    return NotFound();
                }

                if (review.UserId != userId)
                {
                    return Forbid();
                }

                review.Rating = model.Rating;
                review.Comment = model.Comment;

                var success = await reviewService.UpdateReviewAsync(review);

                if (success)
                {
                    TempData["Success"] = "Review updated successfully";
                    return RedirectToAction("Details", "Product", new { id = review.ProductId });
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update review.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating review");
                ModelState.AddModelError("", "Error updating review. Please try again.");
            }

            ViewBag.ReviewId = id;
            var productData = await productService.GetProductByIdAsync(model.ProductId);
            ViewBag.ProductName = productData?.Name;
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int productId)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (userId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var review = await reviewService.GetReviewAsync(id);
                if (review == null)
                {
                    TempData["Error"] = "Review not found";
                    return RedirectToAction("Details", "Product", new { id = productId });
                }

                if (review.UserId != userId)
                {
                    return Forbid();
                }

                var success = await reviewService.DeleteReviewAsync(id);

                if (success)
                {
                    TempData["Success"] = "Review deleted successfully";
                }
                else
                {
                    TempData["Error"] = "Failed to delete review";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error deleting review");
                TempData["Error"] = "Error deleting review. Please try again.";
            }

            return RedirectToAction("Details", "Product", new { id = productId });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyReviews()
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                if (userId == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var reviews = await reviewService.GetUserReviewsAsync(userId);

                var viewModel = reviews.Select(r => new ReviewVM
                {
                    Id = r.Id,
                    ProductId = r.ProductId,
                    ProductName = r.Product.Name,
                    UserName = r.User.FullName ?? r.User.UserName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    IsVerifiedPurchase = r.IsVerifiedPurchase
                }).ToList();

                return View(viewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading user reviews");
                TempData["Error"] = "Error loading your reviews. Please try again.";
                return View(new List<ReviewVM>());
            }
        }
    }
}
