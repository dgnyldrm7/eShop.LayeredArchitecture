using App.Core.DTOs.User;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IAuthService _authService;

        public LoginController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        public async Task<IActionResult> LoginAsync([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ServiceResult.FailResult("Gönderilen model geçersiz."));

            var result = await _authService.LoginAsync(model);

            if (result.isSuccess)
                return Ok(result);

            return Ok(result);
        }
    }
}
