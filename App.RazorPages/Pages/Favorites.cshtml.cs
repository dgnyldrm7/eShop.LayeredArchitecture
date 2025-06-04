using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace App.RazorPages.Pages
{
    [Authorize]
    public class FavoritesModel : PageModel
    {
        private readonly IFavoriteService favoriteService;
        private readonly ICartService cartService;
        public FavoritesModel(IFavoriteService favoriteService, ICartService cartService)
        {
            this.favoriteService = favoriteService;
            this.cartService = cartService;
        }

        public List<ProductDto> FavoriteProducts { get; set; } = new();

        public async Task OnGet()
        {
            var favorites = await favoriteService.GetAllFavoritesAsync();
            FavoriteProducts = favorites.Select(f => new ProductDto
            {
                Id = f.ProductId,
                CartId = f.Product!.CartItems?.FirstOrDefault()?.CartId ?? 0, // Sepet ID'sini al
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

        public async Task<IActionResult> OnPostAddToCart(int productId)
        {
            try
            {
                await cartService.AddCartAsync(productId);
                TempData["CartAdded"] = "Ürün sepete baþarýyla eklendi.";
            }
            catch (Exception ex)
            {
                TempData["CartError"] = "Sepete ürün eklenirken bir hata oluþtu.";
            }

            return RedirectToPage();
        }


        // Favorilerden ürünü silme iþlemi
        public async Task<IActionResult> OnPostRemoveFromFavorites(int productId)
        {
            await favoriteService.DeleteFavoriteAsync(productId);

            TempData["FavoriteRemoved"] = "Ürün favorilerinizden kaldýrýldý.";
            return RedirectToPage();
        }

    }

    public class ProductDto
    {
        public int Id { get; set; }
        public int CartId { get; set; } // Sepet ID'si
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
