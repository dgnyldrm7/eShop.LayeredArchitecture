using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Infrastructure.User;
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
        private readonly ICartItemService cartItemService;
        private readonly ICartService cartService;
        private readonly UserService userService;
        private readonly IProductService productService;
        public FavoritesModel(IFavoriteService favoriteService, ICartService cartService, ICartItemService cartItemService, UserService userService, IProductService productService)
        {
            this.favoriteService = favoriteService;
            this.cartService = cartService;
            this.cartItemService = cartItemService;
            this.userService = userService;
            this.productService = productService;
        }

        public List<ProductDto> FavoriteProducts { get; set; } = new();
        public List<ProductDto> SuggestedProducts { get; set; } = new();

        public async Task OnGet()
        {

            var allProducts = await productService.GetAllProductsAsync();
            var random = new Random();

            SuggestedProducts = allProducts.OrderBy(x => random.Next()).Take(5).Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.RegularPrice,
                ImageUrl = p.FirstPhotoUrl,
            }).ToList();



            var user = await userService.GetCurrentUserAsync();
            if (user == null)
            {
                // Kullanýcý yoksa boþ liste dönebilir veya hata fýrlatabilirsin
                FavoriteProducts = new List<ProductDto>();
                return;
            }

            var userCart = await cartService.GetCartByUserIdAsync(user.Id);

            var favoriteQuery = await favoriteService.GetFavoritesQueryableAsync();

            var favorites = favoriteQuery
                .Include(f => f.Product)
                .Where(x => x.UserId == user.Id)
                .ToList(); 

            var cartItemsQuery = await cartItemService.GetQueryableCartItemsAsync();

            var userCartItems = userCart != null
                ? cartItemsQuery.Where(ci => ci.CartId == userCart.Id).ToList()
                : new List<CartItem>();

            FavoriteProducts = favorites.Select(fav =>
            {
                var matchingCartItem = userCartItems.FirstOrDefault(ci => ci.ProductId == fav.ProductId);

                return new ProductDto
                {
                    Id = fav.ProductId,
                    CartId = matchingCartItem?.CartId ?? 0,
                    Name = fav.Product!.Name,
                    Description = fav.Product!.Description,
                    Price = fav.Product!.RegularPrice,
                    ImageUrl = fav.Product.FirstPhotoUrl,
                    SelectedVariant = matchingCartItem?.SelectedVariant ?? string.Empty
                };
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
        public string? SelectedVariant { get; set; }
    }
}
