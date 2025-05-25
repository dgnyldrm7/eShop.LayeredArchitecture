using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.UI.Pages
{
    public class CartModel : PageModel
    {
        private readonly ICartItemService _cartItemService;
        public List<CartItem> CartItems { get; set; } = new();
        public CartModel(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }
        public async Task OnGetAsync()
        {
            string? userId = User.Identity?.Name;
            if (string.IsNullOrEmpty(userId))
            {
                CartItems = new List<CartItem>();
                return;
            }
            // Kullanıcının aktif sepetini bul
            var cartService = HttpContext.RequestServices.GetService(typeof(ICartService)) as ICartService;
            var cart = (await cartService!.GetAllCartsAsync()).FirstOrDefault(c => c.UserId == userId);
            if (cart != null && cart.CartItems != null)
                CartItems = cart.CartItems;
            else
                CartItems = new List<CartItem>();
        }
    }
}
