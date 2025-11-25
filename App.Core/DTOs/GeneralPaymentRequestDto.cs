namespace App.Core.DTOs
{
    public class GeneralPaymentRequestDto
    {
        public ShippingInputModelDto ShippingInfo { get; set; } = default!;

        /// <summary>
        /// Checkout ekranının hesapladığı total
        /// </summary>
        public decimal? TotalAmount { get; set; }

        /// <summary>
        /// Guest kullanıcılar için zorunlu
        /// </summary>
        public string? SessionId { get; set; }

        public string? CouponCode { get; set; }
        public string? TrackingNumber { get; set; }
    }
}
