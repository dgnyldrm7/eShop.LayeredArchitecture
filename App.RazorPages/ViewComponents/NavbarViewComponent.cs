using App.Core.DTOs.User;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Infrastructure.User;
using App.RazorPages.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class NavbarViewComponent : ViewComponent
    {
        private readonly IProductService productService;
        private readonly IFavoriteService favoriteService;
        private readonly ICartItemService cartItemService;
        private readonly ICartService cartService;
        private readonly UserService userService;


        public NavbarViewComponent(IProductService productService, IFavoriteService favoriteService, ICartItemService cartItemService, ICartService cartService, UserService userService)
        {
            this.productService = productService;
            this.favoriteService = favoriteService;
            this.cartItemService = cartItemService;
            this.cartService = cartService;
            this.userService = userService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int favoriteCount = 0;
            int cartItemCount = 0;
            CartSummaryDto? cartSummary = null;
            var sessionId = HttpContext.Request.Cookies["Morlido_Cart_SessionID"];

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await userService.GetCurrentUserAsync();

                if (!string.IsNullOrEmpty(user?.Id))
                {
                    favoriteCount = await favoriteService.GetCountByUserAsync();
                    cartItemCount = await cartItemService.GetCartItemCountAsync();
                    cartSummary = await cartService.GetCartSummaryAsync(null, null);
                }
            }
            else
            {
                // guest kullanıcı ? sessionId al from cookieden

                cartSummary = await cartService.GetCartSummaryAsync(sessionId, null);
            }

            var model = new NavbarViewModel
            {
                FavoriteCount = favoriteCount,
                BasketItemCount = cartItemCount,
                CartSummary = cartSummary
            };

            return View(model);
        }
    }
}
