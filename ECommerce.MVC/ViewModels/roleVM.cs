using System.ComponentModel.DataAnnotations;

namespace ECommerce.MVC.ViewModels
{
    public class roleVM
    {
        [Required]
        public string RoleName { get; set; }
    }
}
