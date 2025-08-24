using App.Core.DTOs;
using App.Core.Result;

namespace App.Core.Interfaces.Services.PromotionManagement
{
    public interface IAllCouponService
    {
        //Admin için coupon service'leri
        Task<ServiceResult> GetAllCoupons();
        Task<ServiceResult> CreateCoupon(CreateCouponDto createCouponDto);
        Task<bool> DeleteCoupon(int couponId);
        Task<bool> UpdateCoupon(int couponId);



        //User için coupon service'leri
        Task<ServiceResult> GetCouponsForCustomer(string customerId);
        Task<ServiceResult> UseCouponForCustomer(string couponName);
        Task<ServiceResult> UsedCouponForCustomer(string couponName);
        Task<ServiceResult> ExpiredCouponForCustomer(string couponName);
    }
}
