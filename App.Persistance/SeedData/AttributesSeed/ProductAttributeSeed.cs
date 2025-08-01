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
                    new ProductAttribute { Id = 1, Name = "Renk" },
                    new ProductAttribute { Id = 2, Name = "Ölçü" },
                    new ProductAttribute { Id = 3, Name = "Cins" },
                    new ProductAttribute { Id = 4, Name = "Alkol Durumu" },
                    new ProductAttribute { Id = 5, Name = "Desen" },
                    new ProductAttribute { Id = 6, Name = "Kumaş Tipi" },
                    new ProductAttribute { Id = 6, Name = "Materyal" }
                );
        }
    }
}