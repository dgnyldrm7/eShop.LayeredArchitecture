using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.Services.ProductManagement;
using App.Infrastructure.User;

namespace App.RazorPages.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class NavbarCountController : ControllerBase
    {
        private readonly IFavoriteService favoriteService;
        private readonly ICartItemService cartItemService;
        private readonly UserService userService;

        public NavbarCountController(IFavoriteService favoriteService, ICartItemService cartItemService, UserService userService)
        {
            this.favoriteService = favoriteService;
            this.cartItemService = cartItemService;
            this.userService = userService;
        }

        [HttpGet]
        [Route("count")]
        public async Task<IActionResult> GetCounts()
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

            return Ok(new { favoriteCount, cartItemCount });
        }
    }
}
