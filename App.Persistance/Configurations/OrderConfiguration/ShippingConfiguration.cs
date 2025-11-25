using App.Core.Entities.OrderManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations.OrderConfiguration
{
    public class ShippingConfiguration : IEntityTypeConfiguration<Shipping>
    {
        public void Configure(EntityTypeBuilder<Shipping> builder)
        {
            builder.HasKey(s => s.Id);

            builder.ToTable("Shippings");

            builder.Property(x => x.IdentityNumber)
                .HasMaxLength(11)
                .IsRequired(false)
                .IsUnicode(false); // sadece rakam, unicode gerekmez
        }
    }
}