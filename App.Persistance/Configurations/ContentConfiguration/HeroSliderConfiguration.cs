using App.Core.Entities.ContentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations.ContentConfiguration;

public class HeroSliderConfiguration : IEntityTypeConfiguration<HeroSlider>
{
    public void Configure(EntityTypeBuilder<HeroSlider> builder)
    {
        builder.ToTable("HeroSliders");        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Subtitle)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.ImageUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.ButtonText)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Shop Now");

        builder.Property(x => x.ButtonUrl)
            .IsRequired()
            .HasMaxLength(500)
            .HasDefaultValue("/Products");

        builder.Property(x => x.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.StartDate)
            .IsRequired(false);

        builder.Property(x => x.EndDate)
            .IsRequired(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired(false);

        builder.Property(x => x.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // Indexes
        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => new { x.IsActive, x.DisplayOrder });
        builder.HasIndex(x => x.IsDeleted);

        // Query Filter for soft delete
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
