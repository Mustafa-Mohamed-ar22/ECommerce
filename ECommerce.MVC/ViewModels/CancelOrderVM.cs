using System.ComponentModel.DataAnnotations;

namespace ECommerce.MVC.ViewModels
{
    public class CancelOrderVM
    {
        [Required]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Please provide a reason for cancellation")]
        [MaxLength(500)]
        public string Reason { get; set; }
    }
}
