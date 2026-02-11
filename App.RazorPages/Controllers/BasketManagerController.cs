using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketManagerController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        private readonly IProductPriceService productPriceService;
        public BasketManagerController(IProductService productService, ICartService cartService, IProductPriceService productPriceService)
        {
            _productService = productService;
            _cartService = cartService;
            this.productPriceService = productPriceService;
        }

        [HttpPost]
        [Route("product/add-basket")]
        [AllowAnonymous]
        public async Task<ActionResult> AddBasketOnce([FromBody] AddToCartDto dto)
        {
            var product = await _productService.GetProductByIdAsync(dto.ProductId);

            if (product == null)
                return NotFound();

            decimal? price = dto.OptionId.HasValue
                ? await productPriceService.GetPriceAsync(dto.ProductId, dto.OptionId.Value)
                : product.DiscountPrice;

            //  Login kontrolü
            bool isLoggedIn = User?.Identity?.IsAuthenticated == true;

            string cartSessionId = Request.Cookies["Morlido_Cart_SessionID"]!;

            if (!isLoggedIn)
            {
                await _cartService.AddGuestCartAsync(
                    cartSessionId,
                    dto.ProductId,
                    dto.OptionId,
                    price,
                    dto.Quantity
                );

                return Ok(new { isGuest = true });
            }
            else
            {
                await _cartService.AddCartAsync(dto.ProductId, dto.OptionId, price, dto.Quantity);
                return Ok(new { isGuest = false });
            }

        }




        public class AddToCartDto
        {
            public int ProductId { get; set; }
            public int? OptionId { get; set; }
            public int Quantity { get; set; } = default!;
        }
    }
}
