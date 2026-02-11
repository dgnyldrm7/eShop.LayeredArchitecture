using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using App.Infrastructure.User;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly UserService _userService;

        public CartController(ICartService cartService, UserService userService)
        {
            _cartService = cartService;
            _userService = userService;
        }

        // -------------------------------
        // HELPER — Cookie’den Session al
        // -------------------------------
        private string? GetSessionId()
        {
            return Request.Cookies["Morlido_Cart_SessionID"];
        }

        // -------------------------------
        // GET CURRENT CART (LOGIN + GUEST)
        // -------------------------------
        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentCart()
        {
            string? sessionId = GetSessionId();
            string? userId = null;

            var currentUser = await _userService.GetCurrentUserAsync();
            if (currentUser != null)
                userId = currentUser.Id;

            var cart = await _cartService.GetCurrentCartAsync(userId, sessionId);

            return Ok(ServiceResult.SuccessResult("Sepet getirildi.", cart));
        }

        // -------------------------------
        // LOGIN – ADD TO CART
        // -------------------------------
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddCartDto dto)
        {
            try
            {
                await _cartService.AddCartAsync(dto.ProductId, dto.OptionId, dto.Price, dto.Quantity);

                return Ok(ServiceResult.SuccessResult("Ürün sepete eklendi."));
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(ServiceResult.FailResult("Giriş yapılmamış."));
            }
            catch (Exception ex)
            {
                return BadRequest(ServiceResult.FailResult(ex.Message));
            }
        }

        // -------------------------------
        // GUEST – ADD TO CART
        // -------------------------------
        [HttpPost("guest/add")]
        public async Task<IActionResult> AddToGuestCart([FromBody] AddCartDto dto)
        {
            string? sessionId = GetSessionId();

            if (string.IsNullOrEmpty(sessionId))
                return BadRequest(ServiceResult.FailResult("SessionID bulunamadı."));

            await _cartService.AddGuestCartAsync(sessionId, dto.ProductId, dto.OptionId, dto.Price, dto.Quantity);

            return Ok(ServiceResult.SuccessResult("Guest sepete eklendi."));
        }

        // -------------------------------
        // MERGE – GUEST → LOGIN
        // -------------------------------
        [HttpPost("guest/merge")]
        public async Task<IActionResult> MergeGuestCart()
        {
            var currentUser = await _userService.GetCurrentUserAsync();

            if (currentUser == null)
                return Unauthorized(ServiceResult.FailResult("Giriş yapılmamış."));

            string userId = currentUser.Id;
            string? sessionId = GetSessionId();

            if (string.IsNullOrEmpty(sessionId))
                return Ok(ServiceResult.SuccessResult("Guest sepeti bulunamadı."));

            await _cartService.MergeGuestCartAsync(userId, sessionId);

            return Ok(ServiceResult.SuccessResult("Guest sepeti merge edildi."));
        }

        // -------------------------------
        // CLEAR CART
        // -------------------------------
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            string? sessionId = Request.Cookies["Morlido_Cart_SessionID"];

            var currentUser = await _userService.GetCurrentUserAsync();
            string? userId = currentUser?.Id;

            await _cartService.DeleteCartAsync(userId, sessionId);

            return Ok(ServiceResult.SuccessResult("Sepet temizlendi."));
        }


        // -------------------------------
        // UPDATE CART ITEM (Quantity)
        // -------------------------------
        [HttpPut("update")]
        public async Task<IActionResult> UpdateItem([FromBody] CartUpdateDto dto)
        {
            try
            {
                var cart = await _cartService.GetCartByIdAsync(dto.CartId);
                if (cart == null)
                    return NotFound(ServiceResult.FailResult("Sepet bulunamadı."));

                var item = cart.CartItems?.FirstOrDefault(x => x.Id == dto.CartItemId);
                if (item == null)
                    return NotFound(ServiceResult.FailResult("Cart item bulunamadı."));

                item.Quantity = dto.Quantity;
                item.TotalPrice = item.Quantity * item.UnitPrice;

                await _cartService.UpdateCartAsync(cart);

                return Ok(ServiceResult.SuccessResult("Sepet güncellendi."));
            }
            catch (Exception ex)
            {
                return BadRequest(ServiceResult.FailResult(ex.Message));
            }
        }

        // -------------------------------
        // REMOVE ITEM
        // -------------------------------
        [HttpDelete("remove/{cartId}/{itemId}")]
        public async Task<IActionResult> RemoveItem(int cartId, int itemId)
        {
            var cart = await _cartService.GetCartByIdAsync(cartId);
            
            if (cart == null)
                return NotFound(ServiceResult.FailResult("Sepet bulunamadı."));

            var item = cart.CartItems?.FirstOrDefault(x => x.Id == itemId);
            
            if (item == null)
                return NotFound(ServiceResult.FailResult("Ürün sepette bulunamadı."));

            cart!.CartItems!.Remove(item);

            await _cartService.UpdateCartAsync(cart);

            return Ok(ServiceResult.SuccessResult("Ürün sepetten silindi."));
        }


        // -------------------------------
        // CART SUMMARY (PAYMENT için)
        // -------------------------------
        //GET: api/cart/summary?coupon=CODE123
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] string? coupon)
        {
            string? sessionId = Request.Cookies["Morlido_Cart_SessionID"];

            var currentUser = await _userService.GetCurrentUserAsync();
            string? userId = currentUser?.Id;

            // Gerçek sepet verilerini al
            var summary = await _cartService.GetCartSummaryAsync(sessionId, coupon);

            // DTO yapına göre doğru response
            return Ok(new
            {
                subtotal = summary.Subtotal,
                cargo = summary.CargoFee,
                discount = summary.DiscountAmount,
                total = summary.Total,
                isFreeShipping = summary.IsFreeShipping,
                isFirstOrder = summary.IsFirstOrder,
                hasCoupon = summary.HasCoupon,
                couponCode = summary.CouponCode,

                items = summary.Items.Select(i => new
                {
                    cartItemId = i.CartItemId,
                    cartId = summary.CartId,
                    productId = i.ProductId,
                    slug = i.Slug,
                    name = i.Name,
                    firstPhotoUrl = i.FirstPhotoUrl,
                    categoryName = i.CategoryName,
                    attributeOptionValue = i.AttributeOptionValue,
                    unitPrice = i.UnitPrice,
                    quantity = i.Quantity,
                    lineTotal = i.LineTotal
                })
            });
        }


    }

    // DTO'lar
    public class AddCartDto
    {
        public int ProductId { get; set; }
        public int? OptionId { get; set; }
        public decimal? Price { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class CartUpdateDto
    {
        public int CartId { get; set; }
        public int CartItemId { get; set; }
        public int Quantity { get; set; }
    }
}
