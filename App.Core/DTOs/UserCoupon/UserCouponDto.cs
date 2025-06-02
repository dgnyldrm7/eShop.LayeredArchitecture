namespace App.Core.DTOs.UserCoupon
{
    public class UserCouponDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public int CouponId { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UsedAt { get; set; }
        
        // Nested coupon object for JavaScript compatibility
        public CouponInfo Coupon { get; set; } = new CouponInfo();
        
        // Computed properties for frontend (now as settable properties for JSON serialization)
        public string Status { get; set; } = string.Empty;
        public int? RemainingDays { get; set; }
        
        // Helper computed properties (not serialized)
        public bool IsExpired => DateTime.UtcNow > Coupon.EndDate;
        public bool IsValid => Coupon.IsActive && !IsUsed && !IsExpired && DateTime.UtcNow >= Coupon.StartDate;
        
        // Method to calculate and set the computed properties
        public void CalculateComputedProperties()
        {
            Status = IsUsed ? "Used" : IsExpired ? "Expired" : IsValid ? "Valid" : "Invalid";
            RemainingDays = IsExpired ? 0 : (int)(Coupon.EndDate - DateTime.UtcNow).TotalDays;
        }
    }
}
