using App.Core.Entities.OrderManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.OrderSeed
{
    public class ShippingSeedData : IEntityTypeConfiguration<Shipping>
    {
        public void Configure(EntityTypeBuilder<Shipping> builder)
        {
            builder.HasData(
            new Shipping
            {
                Id = 1,
                OrderId = 1,
                CompanyName = "MNG CARGO",
                AddressHeaderName = "123 Main St, Springfield, IL",
                AddressFullName = "test",
                City = "Springfield",
                State = "IL",
                ZipCode = "62701",
                ShippingDate = new DateTime(2023, 1, 1),
                DeliveryDate = new DateTime(2023, 1, 1),
                TrackingNumber = "TRACK123456"                
            }
        );
        }
    }
}
