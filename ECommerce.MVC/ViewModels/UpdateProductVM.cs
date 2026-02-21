using System.ComponentModel.DataAnnotations;

namespace ECommerce.MVC.ViewModels
{
    public class UpdateProductVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 999999.99)]
        [Display(Name = "Price ($)")]
        public decimal Price { get; set; }

        [Range(0, 100)]
        [Display(Name = "Discount (%)")]
        public decimal? Discount { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, int.MaxValue)]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public List<ProductImageVM> ExistingImages { get; set; } = new();
    }
}
