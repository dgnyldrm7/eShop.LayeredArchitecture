using App.Core.Common.Entities;
using App.Core.Enums;

namespace App.Core.Entities.OrderManagment
{
    public class Payment : EntityBase<int>
    {
        public int OrderId { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public PaymentStatus Status { get; set; }

        public DateTime PaymentDate { get; set; }

        public Order? Order { get; set; }   
        
        public int TransactionId { get; set; }

        public Transaction? Transaction { get; set; }

        /*
        //Idempotancy kavramı!
        public string MerchantOid { get; set; } = null!;   // PayTR merchant_oid
        public decimal Amount { get; set; }                // Güvenlik için tutar
        public string? GatewayTransactionId { get; set; } // PayTR'den gelen gerçek işlem id
        */
    }
}