using App.Core.Common.Entities;

namespace App.Core.Entities.OrderManagment
{
    public class TempPaymentSession : EntityBase<int>
    {
        // PayTR'ye gönderdiğimiz ve geri dönecek olan eşsiz sipariş numarası (Idempotency Key)
        public string MerchantOid { get; set; } = null!;

        // Gönderdiğimiz  JSON string'ini tam olarak burada tutacağız
        public string PaymentDataJson { get; set; } = null!;

        // Kullanıcının sepet session'ı (JSON'dan çıkarmak istersen diye, opsiyonel)
        public string? SessionId { get; set; }

        // Idempotency (Eş etkili olma) için en kritik alan! 
        // PayTR iki kere başarılı dönerse, bu true olduğu için ikincisini reddedeceğiz.
        public bool IsProcessed { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
