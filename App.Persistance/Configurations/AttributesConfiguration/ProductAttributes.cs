using App.Core.Entities.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations.AttributesConfiguration
{
    public class ProductAttributes : IEntityTypeConfiguration<ProductAttribute>
    {
        public void Configure(EntityTypeBuilder<ProductAttribute> builder)
        {

            builder.HasMany(a => a.Options)
                .WithOne(o => o.ProductAttribute)
                .HasForeignKey(o => o.ProductAttributeId);

            builder.HasMany(a => a.Values)
                .WithOne(v => v.ProductAttribute)
                .HasForeignKey(v => v.ProductAttributeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}