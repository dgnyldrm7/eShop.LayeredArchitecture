using App.Core.Entities.ContentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.ContentSeed
{
    public class CampaignBannerSeedData : IEntityTypeConfiguration<CampaignBanner>
    {
        public void Configure(EntityTypeBuilder<CampaignBanner> builder)
        {
            builder.HasData(
                new CampaignBanner
                {
                    Id = 1,
                    Title = "Yaz İndirimi",
                    Subtitle = "Sadece ilgili ürünlerde kampanya şartlarınca yüksek indirim oranları sizleri bekliyor.",
                    DiscountText = "İLGİLİ ÜRÜNLERDE 50% İNDİRİM!",
                    EndDate = DateTime.Now.AddDays(30), // 30 days from now
                    ImageUrl = "https://cdn.dsmcdn.com/seller-store/uploads/339080/da94d6ac-17d4-4cc5-9d32-b6639f5805b9.jpeg",
                    ButtonText = "Alışverişe Başla",
                    ButtonLink = "/products/summer-collection",
                    TextColor = "#ffffff",
                    BackgroundColor = "#ff6b35",
                    IsActive = true,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.UtcNow
                },
                new CampaignBanner
                {
                    Id = 2,
                    Title = "Kış Koleksiyonu",
                    Subtitle = "Soğuk havalara hazır olun! En şık kış ürünlerinde büyük kampanya.",
                    DiscountText = "KIŞ ÜRÜNLERİNDE 40% İNDİRİM!",
                    EndDate = DateTime.Now.AddDays(45), // 45 days from now
                    ImageUrl = "https://images.unsplash.com/photo-1483985988355-763728e1935b?w=800",
                    ButtonText = "Keşfet",
                    ButtonLink = "/products/winter-collection",
                    TextColor = "#333333",
                    BackgroundColor = "#e8f4fd",
                    IsActive = true,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.UtcNow
                },
                new CampaignBanner
                {
                    Id = 3,
                    Title = "Flash Sale",
                    Subtitle = "Sadece bugün geçerli! Sınırlı süre sınırlı stok fırsatı kaçırma.",
                    DiscountText = "FLASH SALE 60% İNDİRİM!",
                    EndDate = DateTime.Now.AddHours(12), // 12 hours from now
                    ImageUrl = "https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=800",
                    ButtonText = "Hemen Al",
                    ButtonLink = "/products/flash-sale",
                    TextColor = "#ffffff",
                    BackgroundColor = "#dc3545",
                    IsActive = true,
                    DisplayOrder = 3,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
