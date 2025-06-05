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
        builder.HasIndex(x => x.IsDeleted);        // Query Filter for soft delete
        builder.HasQueryFilter(x => !x.IsDeleted);

        // Seed Data
        builder.HasData(
            new HeroSlider
            {
                Id = 1,
                Title = "Luxurious Living Spaces",
                Subtitle = "Transform your living room with premium furniture that combines comfort, style, and functionality for the modern home.",
                ImageUrl = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                ButtonText = "Explore Collection",
                ButtonUrl = "/Products/LivingRoom",
                DisplayOrder = 1,
                IsActive = true,
                StartDate = DateTime.UtcNow.AddDays(-30),
                EndDate = DateTime.UtcNow.AddDays(90),
                CreatedAt = DateTime.UtcNow.AddDays(-30),
                UpdatedAt = DateTime.UtcNow.AddDays(-5),
                IsDeleted = false
            },
            new HeroSlider
            {
                Id = 2,
                Title = "Elegant Bedroom Collections",
                Subtitle = "Create your perfect sanctuary with our elegant bedroom collections featuring minimalist designs and quality craftsmanship.",
                ImageUrl = "https://images.unsplash.com/photo-1618221195710-dd6b41faaea6?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                ButtonText = "Shop Bedrooms",
                ButtonUrl = "/Products/Bedroom",
                DisplayOrder = 2,
                IsActive = true,
                StartDate = DateTime.UtcNow.AddDays(-25),
                EndDate = DateTime.UtcNow.AddDays(95),
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                UpdatedAt = DateTime.UtcNow.AddDays(-3),
                IsDeleted = false
            },
            new HeroSlider
            {
                Id = 3,
                Title = "Modern Dining Experience",
                Subtitle = "Gather in style with our contemporary dining sets that bring family and friends together in sophisticated comfort.",
                ImageUrl = "https://images.unsplash.com/photo-1555041469-a586c61ea9bc?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                ButtonText = "View Dining Sets",
                ButtonUrl = "/Products/Dining",
                DisplayOrder = 3,
                IsActive = true,
                StartDate = DateTime.UtcNow.AddDays(-20),
                EndDate = DateTime.UtcNow.AddDays(100),
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                IsDeleted = false
            },
            new HeroSlider
            {
                Id = 4,
                Title = "Scandinavian Kitchen Design",
                Subtitle = "Experience clean, functional design with our Scandinavian-inspired kitchen solutions that maximize space and beauty.",
                ImageUrl = "https://images.unsplash.com/photo-1484154218962-a197022b5858?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                ButtonText = "Kitchen Collection",
                ButtonUrl = "/Products/Kitchen",
                DisplayOrder = 4,
                IsActive = true,
                StartDate = DateTime.UtcNow.AddDays(-15),
                EndDate = DateTime.UtcNow.AddDays(105),
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            },
            new HeroSlider
            {
                Id = 5,
                Title = "Stylish Home Office",
                Subtitle = "Create an inspiring workspace with our modern home office furniture designed for productivity and comfort.",
                ImageUrl = "https://images.unsplash.com/photo-1567538096630-e0c55bd6374c?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                ButtonText = "Office Furniture",
                ButtonUrl = "/Products/Office",
                DisplayOrder = 5,
                IsActive = true,
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(110),
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddHours(-2),
                IsDeleted = false
            },
            new HeroSlider
            {
                Id = 6,
                Title = "Summer Sale Collection",
                Subtitle = "Don't miss our exclusive summer deals on premium furniture. Up to 50% off on selected items.",
                ImageUrl = "https://images.unsplash.com/photo-1556228453-efd6c1ff04f6?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                ButtonText = "Shop Sale",
                ButtonUrl = "/Products/Sale",
                DisplayOrder = 6,
                IsActive = false, // Inactive for now
                StartDate = DateTime.UtcNow.AddDays(10),
                EndDate = DateTime.UtcNow.AddDays(80),
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddHours(-6),
                IsDeleted = false
            }
        );
    }
}
