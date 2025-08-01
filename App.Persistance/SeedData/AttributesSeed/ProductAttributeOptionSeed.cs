using App.Core.Entities.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.AttributesSeed
{
    public class ProductAttributeOptionSeed : IEntityTypeConfiguration<ProductAttributeOption>
    {
        public void Configure(EntityTypeBuilder<ProductAttributeOption> builder)
        {
            builder.HasData(

                new ProductAttributeOption { Id = 1, ProductAttributeId = 4, Value = "Alkollü" },
                new ProductAttributeOption { Id = 2, ProductAttributeId = 4, Value = "Alkolsüz" },
                new ProductAttributeOption { Id = 3, ProductAttributeId = 1, Value = "Kırmızı" },
                new ProductAttributeOption { Id = 4, ProductAttributeId = 1, Value = "Mavi" },
                new ProductAttributeOption { Id = 5, ProductAttributeId = 2, Value = "100x200" },
                new ProductAttributeOption { Id = 6, ProductAttributeId = 2, Value = "150x250" }

                );
        }
    }
}
