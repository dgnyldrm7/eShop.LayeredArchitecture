namespace App.Core.DTOs.Coupon
{
    public class CouponResultDto
    {
        public bool IsValid { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? CouponCode { get; set; }
        public bool IsUserCoupon { get; set; }
        public string? Message { get; set; }
    }
}


