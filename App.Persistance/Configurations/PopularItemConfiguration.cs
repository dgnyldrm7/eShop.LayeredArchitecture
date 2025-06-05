using App.Core.Entities.ContentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations
{
    public class PopularItemConfiguration : IEntityTypeConfiguration<PopularItem>
    {
        public void Configure(EntityTypeBuilder<PopularItem> builder)
        {
            builder.ToTable("PopularItems");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.ShopUrl)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.AosDelay)
                .HasMaxLength(50);

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);

            builder.Property(x => x.DisplayOrder)
                .HasDefaultValue(1);            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.HasIndex(x => x.DisplayOrder);
            builder.HasIndex(x => x.IsActive);
        }
    }
}
