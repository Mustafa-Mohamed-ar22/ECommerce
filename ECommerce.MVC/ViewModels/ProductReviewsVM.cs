namespace ECommerce.MVC.ViewModels
{
    public class ProductReviewsVM
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public List<ReviewVM> Reviews { get; set; } = new();
        public bool CanUserReview { get; set; }
        public bool HasUserReviewed { get; set; }
    }
}
