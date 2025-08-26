namespace App.Core.DTOs
{
    public class UpdateCouponDto
    {
        public string? Code { get; set; }
        public decimal DiscountAmount { get; set; }
        public int UsageLimit { get; set; }
        public bool IsActive { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
