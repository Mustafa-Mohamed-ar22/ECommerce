using ECommerce.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ECommerce.Core.Repos
{
    public interface ICouponRepo
    {
        Task<List<Coupon>> GetAllCouponsAsync();
        Task<Coupon> GetCouponByIdAsync(int id);
        Task<Coupon> GetCouponByNameAsync(string name);
        Task<Coupon> CreateCouponAsync(Coupon coupon);
        Task<bool> DeleteCouponAsync(int id);
    }
}
