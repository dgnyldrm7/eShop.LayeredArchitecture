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
        private readonly UserService userService;

        public NavbarViewComponent(IProductService productService, IFavoriteService favoriteService, ICartItemService cartItemService, UserService userService)
        {
            this.productService = productService;
            this.favoriteService = favoriteService;
            this.cartItemService = cartItemService;
            this.userService = userService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int favoriteCount = 0;
            int cartItemCount = 0;

            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var userId = await userService.GetCurrentUserIdAsync();

                if (!string.IsNullOrEmpty(userId))
                {
                    favoriteCount = await favoriteService.GetCountByUserAsync();
                    cartItemCount = await cartItemService.GetCartItemCountAsync();
                }
            }

            var model = new NavbarViewModel
            {
                FavoriteCount = favoriteCount,
                BasketItemCount = cartItemCount
            };

            return View(model);
        }
    }
}
