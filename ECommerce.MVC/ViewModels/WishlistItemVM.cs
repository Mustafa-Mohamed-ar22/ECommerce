namespace ECommerce.MVC.ViewModels
{
    public class WishlistItemVM
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal Price { get; set; }
        public decimal? Discount { get; set; }
        public int StockQuantity { get; set; }
        public DateTime AddedAt { get; set; }
        public string CategoryName { get; set; }

        public decimal FinalPrice => Discount.HasValue ? Price - (Price * Discount.Value / 100) : Price;
        public bool IsInStock => StockQuantity > 0;
    }
}
