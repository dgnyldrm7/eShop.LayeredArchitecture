namespace App.Core.DTOs
{
    public class CreateCouponForUserDto
    {
        public string UserId { get; set; } = default!;
        public int CouponId { get; set; }
        public bool IsUsed { get; set; }
        public DateTime AssignedDate { get; set; }
    }
}