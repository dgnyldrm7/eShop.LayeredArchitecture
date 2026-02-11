using App.Infrastructure.User;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthStatusController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthStatusController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet("is-authenticated")]
        public async Task<IActionResult> IsAuthenticated()
        {

            var IsAuthenticated = await _userService.GetCurrentUserAsync();

            if (IsAuthenticated != null)
            {
                return Ok(new { isAuthenticated = true });
            }
            else
            {
                return Ok(new { isAuthenticated = false });
            }
        }
    }
}
