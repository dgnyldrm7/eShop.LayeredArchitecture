using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.Services.ProductManagement;
using App.Infrastructure.User;
using Microsoft.AspNetCore.Authorization;

namespace App.RazorPages.Controllers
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

        [HttpGet("count")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCounts()
        {
            int favoriteCount = 0;
            int cartItemCount = 0;

            string sessionId = Request.Cookies["Morlido_Cart_SessionID"];

            // ✔ LOGIN KULLANICI
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var user = await userService.GetCurrentUserAsync();

                if (!string.IsNullOrEmpty(user.Id))
                {
                    // FAVORI SAYISI
                    favoriteCount = await favoriteService.GetCountByUserAsync();

                    // USER CART
                    cartItemCount = await cartItemService.GetCartItemCountAsync();

                    return Ok(new { favoriteCount, cartItemCount });
                }
            }

            // ✔ GUEST KULLANICI (SessionId ile sepet çekilecek)
            if (!string.IsNullOrEmpty(sessionId))
            {
                cartItemCount = await cartItemService.GetCartItemCountBySessionIdAsync(sessionId);
            }

            return Ok(new { favoriteCount, cartItemCount });
        }




    }
}
