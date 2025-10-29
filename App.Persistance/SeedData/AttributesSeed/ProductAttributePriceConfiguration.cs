using App.Core.Entities.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.AttributesSeed
{
    public class ProductAttributePriceConfiguration : IEntityTypeConfiguration<ProductAttributePrice>
    {
        public void Configure(EntityTypeBuilder<ProductAttributePrice> builder)
        {
            builder.HasData(
                new ProductAttributePrice
                {
                    Id = 1,
                    ProductId = 1,
                    ProductAttributeOptionId = 5, // "100x120"
                    Price = 100.00m
                },
                new ProductAttributePrice
                {
                    Id = 2,
                    ProductId = 1,
                    ProductAttributeOptionId = 6, // "50x120"
                    Price = 50.00m
                }
            );
        }
    }

}
