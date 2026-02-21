using ECommerce.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.MVC.ViewModels
{
    public class PaymentSelectionVM
    {
        [Required(ErrorMessage = "Please select a payment method")]
        public PaymentMethod PaymentMethod { get; set; }
    }
}
