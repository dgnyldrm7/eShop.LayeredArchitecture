using App.Core.Entities.ContentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations.ContentConfiguration
{
    public class CampaignBannerConfiguration : IEntityTypeConfiguration<CampaignBanner>
    {
        public void Configure(EntityTypeBuilder<CampaignBanner> builder)
        {
            builder.ToTable("CampaignBanners");
            
            builder.HasKey(cb => cb.Id);
            
            builder.Property(cb => cb.Title)
                .IsRequired()
                .HasMaxLength(200);
                
            builder.Property(cb => cb.Subtitle)
                .IsRequired()
                .HasMaxLength(500);
                
            builder.Property(cb => cb.DiscountText)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(cb => cb.EndDate)
                .IsRequired();
                
            builder.Property(cb => cb.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);
                
            builder.Property(cb => cb.ButtonText)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("SHOP NOW");
                
            builder.Property(cb => cb.ButtonLink)
                .IsRequired()
                .HasMaxLength(500)
                .HasDefaultValue("#");
                
            builder.Property(cb => cb.TextColor)
                .IsRequired()
                .HasMaxLength(7)
                .HasDefaultValue("#333333");
                
            builder.Property(cb => cb.BackgroundColor)
                .IsRequired()
                .HasMaxLength(7)
                .HasDefaultValue("#ffffff");
                
            builder.Property(cb => cb.IsActive)
                .IsRequired()
                .HasDefaultValue(true);
                
            builder.Property(cb => cb.DisplayOrder)
                .IsRequired()
                .HasDefaultValue(0);
                
            // Index for better query performance
            builder.HasIndex(cb => new { cb.IsActive, cb.DisplayOrder })
                .HasDatabaseName("IX_CampaignBanners_IsActive_DisplayOrder");
                
            builder.HasIndex(cb => cb.EndDate)
                .HasDatabaseName("IX_CampaignBanners_EndDate");
        }
    }
}
