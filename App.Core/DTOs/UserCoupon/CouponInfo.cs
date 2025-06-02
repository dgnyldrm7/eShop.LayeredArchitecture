namespace App.Core.DTOs.UserCoupon;

public class CouponInfo
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal DiscountValue { get; set; }
    public string DiscountType { get; set; } = "Amount"; // Amount or Percentage
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    public int UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
}