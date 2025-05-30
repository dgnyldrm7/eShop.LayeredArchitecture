using Microsoft.AspNetCore.Mvc;
using App.RazorPages.Viewmodels;

namespace App.RazorPages.ViewComponents
{
    public class CampaignBannerViewComponent : ViewComponent
    {        public IViewComponentResult Invoke()
        {
            var model = new TimedCampaignBannerViewModel
            {
                Banners = GenerateSampleCampaigns()
            };

            return View(model);
        }

        private List<CampaignBanner> GenerateSampleCampaigns()
        {
            return new List<CampaignBanner>
            {
                new CampaignBanner
                {
                    Id = 1,
                    Title = "Yaz İndirimi",
                    Subtitle = "Sadece ilgili ürünlerde kampanya şartlarınca yüksek indirim oranları sizleri bekliyor.",
                    DiscountText = "İLGİLİ ÜRÜNLERDE 50% İNDİRİM!",
                    EndDate = DateTime.Now.AddDays(7), // 7 days from now
                    ImageUrl = "https://cdn.dsmcdn.com/seller-store/uploads/339080/da94d6ac-17d4-4cc5-9d32-b6639f5805b9.jpeg",
                    ButtonText = "Alışverişe Başla",
                    ButtonLink = "/products/summer-collection",
                    TextColor = "#ffffff",
                    BackgroundColor = "#ff6b35",
                    IsActive = true
                },
                new CampaignBanner
                {
                    Id = 2,
                    Title = "Cyber Week",
                    Subtitle = "Biggest tech deals of the year - Don't miss out!",
                    DiscountText = "UP TO 70% OFF",
                    EndDate = DateTime.Now.AddDays(3), // 3 days from now
                    ImageUrl = "https://images.unsplash.com/photo-1498049794561-7780e7231661?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                    ButtonText = "EXPLORE DEALS",
                    ButtonLink = "/products/electronics",
                    TextColor = "#ffffff",
                    BackgroundColor = "#1a1a1a",
                    IsActive = true
                },
                new CampaignBanner
                {
                    Id = 3,
                    Title = "Home & Garden",
                    Subtitle = "Transform your living space with elegant furniture",
                    DiscountText = "SAVE 40%",
                    EndDate = DateTime.Now.AddDays(12), // 12 days from now
                    ImageUrl = "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?ixlib=rb-4.0.3&auto=format&fit=crop&w=800&q=80",
                    ButtonText = "DISCOVER MORE",
                    ButtonLink = "/products/furniture",
                    TextColor = "#333333",
                    BackgroundColor = "#f8f8f8",
                    IsActive = true
                }
            };
        }
    }
}
