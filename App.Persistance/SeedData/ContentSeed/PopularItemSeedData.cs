using App.Core.Entities.ContentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.ContentSeed
{
    public class PopularItemSeedData : IEntityTypeConfiguration<PopularItem>
    {
        public void Configure(EntityTypeBuilder<PopularItem> builder)
        {
            builder.HasData(
                new PopularItem
                {
                    Id = 1,
                    Name = "Wireless Headphones",
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=300&h=300&fit=crop",
                    ShopUrl = "/products/wireless-headphones",
                    AosDelay = "0",
                    IsActive = true,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new PopularItem
                {
                    Id = 2,
                    Name = "Smart Watch",
                    ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=300&h=300&fit=crop",
                    ShopUrl = "/products/smart-watch",
                    AosDelay = "200",
                    IsActive = true,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.UtcNow
                },
                new PopularItem
                {
                    Id = 3,
                    Name = "Bluetooth Speaker",
                    ImageUrl = "https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=300&h=300&fit=crop",
                    ShopUrl = "/products/bluetooth-speaker",
                    AosDelay = "400",
                    IsActive = true,
                    DisplayOrder = 3,
                    CreatedAt = DateTime.UtcNow
                },
                new PopularItem
                {
                    Id = 4,
                    Name = "Gaming Mouse",
                    ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db?w=300&h=300&fit=crop",
                    ShopUrl = "/products/gaming-mouse",
                    AosDelay = "600",
                    IsActive = true,
                    DisplayOrder = 4,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
