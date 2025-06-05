using App.Core.Entities.ContentManagement;

namespace App.Persistance.SeedData.ContentSeed;

public static class HeroSliderSeed
{
    public static List<HeroSlider> GetHeroSliders()
    {        return new List<HeroSlider>
        {
            new HeroSlider
            {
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
                UpdatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new HeroSlider
            {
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
                UpdatedAt = DateTime.UtcNow.AddDays(-3)            },
            new HeroSlider
            {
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
                UpdatedAt = DateTime.UtcNow.AddDays(-1)            },
            new HeroSlider
            {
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
                UpdatedAt = DateTime.UtcNow            },
            new HeroSlider
            {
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
                UpdatedAt = DateTime.UtcNow.AddHours(-2)            },
            new HeroSlider
            {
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
                UpdatedAt = DateTime.UtcNow.AddHours(-6)
            }
        };
    }
}
