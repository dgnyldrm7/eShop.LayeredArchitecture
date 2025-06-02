using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    [Authorize]
    public class FavoritesModel : PageModel
    {
        public List<ProductDto> FavoriteProducts { get; set; } = new();

        public void OnGet()
        {
            // Örnek veri - veritabanýndan çekilecek
            FavoriteProducts = new List<ProductDto>
        {
            new() { Id = 1, Name = "Bluetooth Kulaklýk", Price = 499.99M, ImageUrl = "/images/kulaklik.jpg", Description = "Yüksek kaliteli ses ile müzik keyfini çýkarýn." },
            new() { Id = 2, Name = "Akýllý Saat", Price = 899.99M, ImageUrl = "/images/saat.jpg", Description = "Kalp ritmi, adým sayar ve daha fazlasý." },
        };
        }

        public IActionResult OnPostRemove(int productId)
        {
            // Burada favorilerden silme iþlemini yaparsýn
            return RedirectToPage();
        }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
