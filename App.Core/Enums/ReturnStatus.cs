namespace App.Core.Enums
{
    public enum ReturnStatus
    {
        Pending,       // Müşteri talep oluşturdu
        Approved,      // Admin onayladı
        Rejected,      // Admin reddetti
        InShipping,    // Müşteri ürünü kargoya verdi
        Received,      // Firma ürünü aldı
        Refunded       // Para iadesi yapıldı
    }
}