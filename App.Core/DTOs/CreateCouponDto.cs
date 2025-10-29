namespace App.Core.DTOs
{
    public sealed class CreateCouponDto
    {
        public string Code { get; set; } = default!;
        public double DiscountAmount { get; set; }
        public int UsageLimit { get; set; }
        public int UsedCount { get; set; }
        public bool IsActive { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int SellerId { get; set; } = 1; //Admin Id
    }
}
