using App.Core.DTOs.User;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriberController : ControllerBase
    {
        private readonly ISubscriberService subscriberService;
        public SubscriberController(ISubscriberService subscriberService)
        {
            this.subscriberService = subscriberService;
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> AddSubscribe([FromBody] SubscriberDto dto)
        {
            var result = await subscriberService.AddSubscribeAsync(dto);

            if (!result.isSuccess)
                return BadRequest(result); // 400 + hata mesajı

            return Ok(result); // 200 + başarı mesajı
        }

        [HttpDelete]
        [Route("unsubscribe")]
        public async Task<IActionResult> RemoveSubscribe([FromBody] int userId)
        {
            await subscriberService.RemoveSubscriberAsync(userId);

            return Ok(ServiceResult.SuccessResult("Unsubscription successful", userId));
        }
    }
}
