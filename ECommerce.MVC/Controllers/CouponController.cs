using ECommerce.Core.Constants;
using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ECommerce.MVC.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]
    public class CouponController : Controller
    {
        private readonly ICouponRepo _couponService;

        public CouponController(ICouponRepo couponService)
        {
            _couponService = couponService;
        }

        public async Task<IActionResult> Index()
        {
            var coupons = await _couponService.GetAllCouponsAsync();
            return View(coupons);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CouponVM model)
        {
            if (ModelState.IsValid)
            {
                var coupon = new Coupon
                {
                    Code = model.Code,
                    DiscountValue = model.DiscountValue,
                    IsPercentage = model.IsPercentage
                };

                await _couponService.CreateCouponAsync(coupon);
                TempData["Success"] = "Coupon added successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to add coupon. Invalid data.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _couponService.DeleteCouponAsync(id);
            if (result)
            {
                TempData["Success"] = "Coupon deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to delete coupon.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
