using App.Core.Entities.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.AttributesSeed
{
    public class ProductAttributeSeed : IEntityTypeConfiguration<ProductAttribute>
    {
        public void Configure(EntityTypeBuilder<ProductAttribute> builder)
        {
            builder.HasData
                (
                    new ProductAttribute { Id = 1, Name = "Renk", CategoryId = 1},
                    new ProductAttribute { Id = 2, Name = "Ölçü", CategoryId = 1 },
                    new ProductAttribute { Id = 3, Name = "Cins", CategoryId = 1 },
                    new ProductAttribute { Id = 4, Name = "Alkol Durumu", CategoryId = 2 },
                    new ProductAttribute { Id = 5, Name = "Desen", CategoryId = 1 },
                    new ProductAttribute { Id = 6, Name = "Kumaş Tipi", CategoryId = 1 }
                );
        }
    }
}