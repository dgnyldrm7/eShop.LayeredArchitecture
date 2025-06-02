using App.Core.Entities.PromotionManagment;
using App.Core.Result;

namespace App.Core.Interfaces.Services.PromotionManagement
{
    public interface ICouponService
    {
        Task<(string, Coupon?)> CreateCouponAsync(Coupon coupon);
        bool IsCouponValid(string couponCode);
        Task<List<UserCoupon>> GetUserCouponsAsync(string userId);
        Task<List<UserCoupon>> GetValidUserCouponsAsync(string userId);
        Task<ServiceResult> UseCouponAsync(string userCouponId);
        Task<ServiceResult> CancelCouponAsync(string userCouponId);
        ServiceResult HasUserCoupon(string userId, int couponId);
        Task<ServiceResult> DeactivateCouponAsync(int couponId);
        Task<ServiceResult> AssignCouponToUserAsync(string userId, int couponId);
        Task<Coupon?> ApplyCouponByCodeAsync(string code);
    }
}
