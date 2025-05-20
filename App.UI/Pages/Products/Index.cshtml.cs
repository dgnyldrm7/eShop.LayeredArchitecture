using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.UI.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly IFavoriteService _favoriteService;
        private readonly ICartItemService _cartItemService;
        private readonly ICartService _cartService;
        public List<Product> Products { get; set; } = new();
        public string? Message { get; set; }

        public IndexModel(IProductService productService, IFavoriteService favoriteService, ICartItemService cartItemService, ICartService cartService)
        {
            _productService = productService;
            _favoriteService = favoriteService;
            _cartItemService = cartItemService;
            _cartService = cartService;
        }

        public async Task OnGetAsync()
        {
            Products = (await _productService.GetAllProductsAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string action, int productId)
        {
            string? userId = User.Identity?.Name;
            if (string.IsNullOrEmpty(userId))
            {
                Message = "Lütfen giriş yapınız.";
                Products = (await _productService.GetAllProductsAsync()).ToList();
                return Page();
            }
            if (action == "addToCart")
            {
                var cart = (await _cartService.GetAllCartsAsync()).FirstOrDefault(c => c.UserId == userId);
                if (cart == null)
                {
                    cart = new App.Core.Entities.UserManagment.Cart { UserId = userId };
                    await _cartService.AddCartAsync(cart);
                }
                await _cartItemService.AddCartItemAsync(new App.Core.Entities.UserManagment.CartItem { ProductId = productId, CartId = cart.Id, Quantity = 1 });
                Message = "Ürün sepete eklendi.";
            }
            else if (action == "addToFavorites")
            {
                await _favoriteService.AddFavoriteAsync(new App.Core.Entities.UserManagment.Favorite { ProductId = productId, UserId = userId });
                Message = "Ürün favorilere eklendi.";
            }
            Products = (await _productService.GetAllProductsAsync()).ToList();
            return Page();
        }
    }
}
