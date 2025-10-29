using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents;

public class HeroSliderViewComponent : ViewComponent
{
    public class HeroSlide
    {
        public string ImageUrl { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string ButtonText { get; set; } = "Shop Now";
        public string ButtonUrl { get; set; } = "/Products";

        // Yeni property: yazıyı göster/gizle
        public bool ShowContent { get; set; } = true;
    }

    public class HeroSliderViewModel
    {
        public List<HeroSlide> Slides { get; set; } = new();
        public int AutoSlideInterval { get; set; } = 5000; // 5 seconds
    }

    public IViewComponentResult Invoke()
    {
        var model = new HeroSliderViewModel
        {
            Slides = new List<HeroSlide>
            {
                new HeroSlide
                {
                    ImageUrl = "/Shopwwwroot/baharBanner3.jpg",
                    ShowContent = false // sadece görsel olacak
                },
                new HeroSlide
                {
                    ImageUrl = "/Shopwwwroot/tekstilBanner2.jpg",
                    Title = "Luxurious Living Spaces",
                    Subtitle = "Transform your living room with premium furniture that combines comfort, style, and functionality for the modern home.",
                    ButtonText = "Explore Collection",
                    ButtonUrl = "/Products/LivingRoom"
                },
                new HeroSlide
                {
                    ImageUrl = "/Shopwwwroot/morlidoBanner.jpg",
                    Title = "Elegant Bedroom Collections",
                    Subtitle = "Create your perfect sanctuary with our elegant bedroom collections featuring minimalist designs and quality craftsmanship.",
                    ButtonText = "Shop Bedrooms",
                    ButtonUrl = "/Products/Bedroom"
                },
                new HeroSlide
                {
                    ImageUrl = "https://images.unsplash.com/photo-1555041469-a586c61ea9bc?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                    Title = "Modern Dining Experience",
                    Subtitle = "Gather in style with our contemporary dining sets that bring family and friends together in sophisticated comfort.",
                    ButtonText = "View Dining Sets",
                    ButtonUrl = "/Products/Dining"
                },
                new HeroSlide
                {
                    ImageUrl = "https://images.unsplash.com/photo-1484154218962-a197022b5858?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                    Title = "Scandinavian Kitchen Design",
                    Subtitle = "Experience clean, functional design with our Scandinavian-inspired kitchen solutions that maximize space and beauty.",
                    ButtonText = "Kitchen Collection",
                    ButtonUrl = "/Products/Kitchen"
                },
                new HeroSlide
                {
                    ImageUrl = "https://images.unsplash.com/photo-1567538096630-e0c55bd6374c?ixlib=rb-4.0.3&auto=format&fit=crop&w=2070&q=80",
                    Title = "Stylish Home Office",
                    Subtitle = "Create an inspiring workspace with our modern home office furniture designed for productivity and comfort.",
                    ButtonText = "Office Furniture",
                    ButtonUrl = "/Products/Office"
                }
            },
            AutoSlideInterval = 6000
        };

        return View(model);
    }
}