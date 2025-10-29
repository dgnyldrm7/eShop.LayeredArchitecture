namespace App.Core.DTOs.UserCoupon
{
    public class UserCouponListDto
    {
        public List<UserCouponDto> ValidCoupons { get; set; } = new();
        public List<UserCouponDto> UsedCoupons { get; set; } = new();
        public List<UserCouponDto> ExpiredCoupons { get; set; } = new();
        public int TotalCoupons => ValidCoupons.Count + UsedCoupons.Count + ExpiredCoupons.Count;
        public int ValidCouponsCount => ValidCoupons.Count;
        public decimal TotalSavingsAmount => UsedCoupons.Sum(c => c.Coupon.DiscountValue);
    }
}
