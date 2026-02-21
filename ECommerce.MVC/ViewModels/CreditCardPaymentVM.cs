using System.ComponentModel.DataAnnotations;

namespace ECommerce.MVC.ViewModels
{
    public class CreditCardPaymentVM
    {
        [Required(ErrorMessage = "Card holder name is required")]
        [MaxLength(50)]
        [Display(Name = "Card Holder Name")]
        public string CardHolderName { get; set; }

        [Required(ErrorMessage = "Card number is required")]
        [CreditCard(ErrorMessage = "Invalid card number")]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Expiry date is required")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/([0-9]{2})$", ErrorMessage = "Invalid expiry date (MM/YY)")]
        [Display(Name = "Expiry Date (MM/YY)")]
        public string ExpiryDate { get; set; }

        [Required(ErrorMessage = "CVV is required")]
        [RegularExpression(@"^[0-9]{3,4}$", ErrorMessage = "Invalid CVV")]
        [Display(Name = "CVV")]
        public string CVV { get; set; }
    }
}
