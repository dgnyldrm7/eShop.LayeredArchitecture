using App.Core.Result;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using App.Infrastructure.User;

namespace App.RazorPages.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;
        private readonly UserService _userService;

        public CartItemController(ICartItemService cartItemService, UserService userService)
        {
            _cartItemService = cartItemService;
            _userService = userService;
        }

        private string? GetSessionId() =>
            Request.Cookies["Morlido_Cart_SessionID"];

        // -------------------------------------------------
        // GET ALL CART ITEMS (LOGIN USER)
        // -------------------------------------------------
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _cartItemService.GetAllCartItemsAsync();
            return Ok(ServiceResult.SuccessResult("Sepet ürünleri getirildi.", items));
        }

        // -------------------------------------------------
        // GET CART ITEM BY ID
        // -------------------------------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _cartItemService.GetCartItemByIdAsync(id);

            if (item == null)
                return NotFound(ServiceResult.FailResult("Ürün bulunamadı."));

            return Ok(ServiceResult.SuccessResult("Sepet ürünü getirildi.", item));
        }


        // -------------------------------------------------
        // UPDATE CART ITEM
        // -------------------------------------------------
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateCartItemDto dto)
        {
            var item = await _cartItemService.GetCartItemByIdAsync(dto.CartItemId);
            if (item == null)
                return NotFound(ServiceResult.FailResult("CartItem bulunamadı."));

            item.Quantity = dto.Quantity;
            item.TotalPrice = item.Quantity * item.UnitPrice;

            await _cartItemService.UpdateCartItemAsync(item);

            return Ok(ServiceResult.SuccessResult("Ürün güncellendi."));
        }

        // -------------------------------------------------
        // REMOVE CART ITEM
        // -------------------------------------------------
        [HttpDelete("remove/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _cartItemService.DeleteCartItemAsync(id);
            return Ok(ServiceResult.SuccessResult("Ürün silindi."));
        }
    }

    // DTO'lar
    public class AddCartItemDto
    {
        public int ProductId { get; set; }
        public int? OptionId { get; set; }
        public decimal? Price { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class UpdateCartItemDto
    {
        public int CartItemId { get; set; }
        public int Quantity { get; set; }
    }
}
