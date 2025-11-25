using App.Core.DTOs;
using App.Core.Entities.PromotionManagment;
using App.Core.Result;

namespace App.Core.Interfaces.Services.PromotionManagement
{
    public interface IAllCouponService
    {
        //Admin için coupon service'leri
        Task<ServiceResult<Coupon>> GetCouponById(int couponId);
        Task<ServiceResult> GetAllCoupons();
        Task<ServiceResult> GetAllAssignedCoupons();
        Task<ServiceResult> RemovedAssignedCoupons(int userCouponId);
        Task<ServiceResult> CreateCoupon(CreateCouponDto createCouponDto);
        Task<ServiceResult> CreateCuponForUser(CreateCouponForUserDto createCouponForUserDto);
        Task<bool> DeleteCoupon(int couponId);
        Task<bool> UpdateCoupon(UpdateCouponDto updateCouponDto, int couponId);


        Task<ServiceResult> ConsumeCouponAsync(string couponName, string? userId, string? sessionId);

        Task<ServiceResult> CheckCouponExists(string couponName);
        //User için coupon service'leri
        Task<ServiceResult> GetCouponsForCustomer(string customerId);
        Task<ServiceResult> CheckCouponForCustomer(string couponName, string userId);
        Task<ServiceResult> ConsumeCouponForCustomer(string couponName, string userId);
        Task<ServiceResult> UsedCouponForCustomer(string couponName);
        Task<ServiceResult> ExpiredCouponForCustomer(string couponName);
    }
}
