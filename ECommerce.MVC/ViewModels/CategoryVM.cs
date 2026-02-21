using System.ComponentModel.DataAnnotations;

namespace ECommerce.MVC.ViewModels
{
	public class CategoryVM
    {
        public int? Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
