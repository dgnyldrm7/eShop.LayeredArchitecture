using App.Core.Common.Entities;
using App.Core.Entities.UserManagment;
using App.Core.Enums;

namespace App.Core.Entities.OrderManagment
{
    public class Order : EntityBase<int>
    {
        public string? UserId { get; set; }
        public string? SessionId { get; set; }
        public OrderInvoiceType InvoiceType { get; set; }
        public AppUser? AppUser { get; set; }
        public OrderStatus Status { get; set; } 
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }      
        public int? PaymentId { get; set; }
        public Payment? Payment { get; set; }
        public List<OrderItem>? OrderItems { get; set; }
        public int? ShippingId { get; set; }
        public Shipping? Shipping { get; set; }


    }
}