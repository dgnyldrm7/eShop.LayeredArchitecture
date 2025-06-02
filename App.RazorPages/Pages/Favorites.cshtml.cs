using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    [Authorize]
    public class FavoritesModel : PageModel
    {
        private readonly IFavoriteService favoriteService;

        public FavoritesModel(IFavoriteService favoriteService)
        {
            this.favoriteService = favoriteService;
        }

        public List<ProductDto> FavoriteProducts { get; set; } = new();

        public async Task OnGet()
        {
            var favorites = await favoriteService.GetAllFavoritesAsync();
            FavoriteProducts = favorites.Select(f => new ProductDto
            {
                Id = f.ProductId,
                Name = f.Product!.Name,
                Description = f.Product.Description,
                Price = f.Product.RegularPrice,
                ImageUrl = f.Product.FirstPhotoUrl
            }).ToList();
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
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
