using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService productService;
        public ProductController(IProductService productService)
        {
            this.productService = productService;
        }


        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 8)
        {
            var data = await productService.GetPagedProductsAsync(page, pageSize);

            return Ok(new
            {
                page,
                pageSize,
                data
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await productService.GetAllProductsForViewComponentAsync();

            return Ok(new
            {
                products
            });
        }


        [HttpGet("category")]
        public async Task<IActionResult> GetProductsWithCategoryAsync(
            string categorySlug, int page = 1, int pageSize = 8)
        {
            var (products, totalCount) =
                await productService.GetProductsWithCategoryAsync(categorySlug, page, pageSize);

            return Ok(new
            {
                total = totalCount,
                page,
                pageSize,
                products
            });
        }

    }
}
