using App.Core.Entities.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations.AttributesConfiguration
{
    public class ProductAttributePriceConfiguration : IEntityTypeConfiguration<ProductAttributePrice>
    {
        public void Configure(EntityTypeBuilder<ProductAttributePrice> builder)
        {
            builder.HasKey(p => p.Id);

            // Product ilişkisi
            builder.HasOne(p => p.Product)
                .WithMany(p => p.AttributePrices) // Product sınıfına ICollection ekleyeceğiz
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // ProductAttributeOption ilişkisi
            builder.HasOne(p => p.ProductAttributeOption)
                .WithMany() // Geriye doğru navigation yoksa boş bırak
                .HasForeignKey(p => p.ProductAttributeOptionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Fiyat alanı
            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
        }
    }

}
