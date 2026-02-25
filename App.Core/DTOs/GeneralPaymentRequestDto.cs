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

        //Giriş yapmışsa userId sini alıyoruz!
        public string? UserId { get; set; }

        public string? CouponCode { get; set; }
        public string? TrackingNumber { get; set; }





        // --- YENİ ALANLAR ---
        public bool IsQuickBuy { get; set; } // Flag: Bu bir hızlı satın alma mı?
        public int? ProductId { get; set; }
        public int? Quantity { get; set; }
        public int? ProductAttributeOptionId { get; set; }
    }
}
