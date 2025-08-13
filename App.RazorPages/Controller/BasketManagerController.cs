using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Services.Services.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controller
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
        public async Task<ActionResult> AddBasketOnce([FromBody] AddToCartDto dto)
        {
            var product = await _productService.GetProductByIdAsync(dto.ProductId);

            if (product == null)
            {
                return NotFound();
            }

            // OptionId varsa fiyatı al, yani ilgili ürün eğer ölçüsü varsa optionId devreye girer!
            decimal? price = null;

            if (dto.OptionId.HasValue)
            {
                price = await productPriceService.GetPriceAsync(dto.ProductId, dto.OptionId.Value);
            }

            await _cartService.AddCartAsync(dto.ProductId, dto.OptionId, price, dto.Quantity);

            return Ok();
        }


        public class AddToCartDto
        {
            public int ProductId { get; set; }
            public int? OptionId { get; set; }
            public int Quantity { get; set; } = default!;
        }
    }
}
