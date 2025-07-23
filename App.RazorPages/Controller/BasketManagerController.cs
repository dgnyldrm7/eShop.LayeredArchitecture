using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketManagerController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        public BasketManagerController(IProductService productService, ICartService cartService)
        {
            _productService = productService;
            _cartService = cartService;
        }

        [HttpPost]
        [Route("product/add-basket")]
        public async Task<ActionResult> AddBasketOnce([FromForm] int productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);

            if (product == null)
            {
                return NotFound();
            }

            await _cartService.AddCartAsync(product.Id);

            return Ok();
        }
    }
}
