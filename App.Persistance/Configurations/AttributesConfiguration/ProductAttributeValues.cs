using App.Core.Entities.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations.AttributesConfiguration
{
    public class ProductAttributeValues : IEntityTypeConfiguration<ProductAttributeValue>
    {
        public void Configure(EntityTypeBuilder<ProductAttributeValue> builder)
        {
            builder.HasOne(pv => pv.Product)
                .WithMany(p => p.AttributeValues)
                .HasForeignKey(pv => pv.ProductId);

            builder.HasOne(p => p.ProductAttribute)
                .WithMany()
                .HasForeignKey(pv => pv.ProductAttributeId);

            builder.HasOne(pv => pv.ProductAttributeOption)
                .WithMany()
                .HasForeignKey(pv => pv.ProductAttributeOptionId);
        }
    }
}
