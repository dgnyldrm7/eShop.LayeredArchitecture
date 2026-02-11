using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controllers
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


        // GET /api/product/paged?page=1&pageSize=8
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


        // GET /api/product (4 tane felan ürün çekiyor!)
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await productService.GetAllProductsForViewComponentAsync();

            return Ok(new
            {
                products
            });
        }


        // GET /api/product/category?categorySlug=some-slug&page=1&pageSize=8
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


        // GET /api/product/load?page=1&pageSize=8
        [HttpGet("load")]
        public async Task<IActionResult> GetProductsWithLoadAsync(int page = 1, int pageSize = 8)
        {
            var (products, totalCount) =
                await productService.GetProductsWithLoadAsync(page, pageSize);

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
