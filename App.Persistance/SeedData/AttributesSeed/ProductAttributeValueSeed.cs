using App.Core.Entities.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.AttributesSeed
{
    public class ProductAttributeValueSeed : IEntityTypeConfiguration<ProductAttributeValue>
    {
        public void Configure(EntityTypeBuilder<ProductAttributeValue> builder)
        {
            builder.HasData(
                new ProductAttributeValue { Id = 1, ProductId = 1, ProductAttributeId = 2, ProductAttributeOptionId = 5 },
                new ProductAttributeValue { Id = 2, ProductId = 1, ProductAttributeId = 1, ProductAttributeOptionId = 3 }
                );
        }
    }
}
