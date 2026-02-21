namespace ECommerce.MVC.ViewModels
{
    public class CouponVM
    {
        public string Code { get; set; }
        public decimal DiscountValue { get; set; }
        public bool IsPercentage { get; set; }
    }
}
