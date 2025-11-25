using App.Core.Common.Entities;

namespace App.Core.Entities.OrderManagment
{
    public class Shipping : EntityBase<int>
    {
        public string CompanyName { get; set; } = default!;
        public string TrackingNumber { get; set; } = default!;
        
        public string? CargoNumber { get; set; }
        
        public string? IdentityNumber { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerLastName { get;set; }
        public string AddressHeaderName { get; set; } = default!;
        public string AddressFullName { get; set; } = default!;

        public string City { get; set; } = default!;
        public string State { get; set; } = default!;

        public string? Neighborhood { get; set; } 

        public string ZipCode { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public DateTime ShippingDate { get; set; }
        public DateTime DeliveryDate { get; set; }
    }
}