using System.ComponentModel.DataAnnotations;

namespace ECommerce.MVC.ViewModels
{
    public class PayPalPaymentVM
    {
        [Required(ErrorMessage = "PayPal email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "PayPal Email")]
        public string PayPalEmail { get; set; }
    }
}
