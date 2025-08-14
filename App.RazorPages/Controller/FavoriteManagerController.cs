using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace App.RazorPages.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoriteManagerController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;
        private readonly IProductService _productService;

        public FavoriteManagerController(IFavoriteService favoriteService, IProductService productService)
        {
            _favoriteService = favoriteService;
            _productService = productService;
        }

        [HttpPost]
        [Route("product/add-favorite")]
        public async Task<IActionResult> AddFavoriteOnce([FromForm] int productId, [FromForm] int? optionId)
        {
            var product = await  _productService.GetProductByIdAsync(productId);

            if (product == null)
            {
                return BadRequest("Product, bulunamadı!");
            }

            var favoriteList = await _favoriteService.GetAllFavoritesAsync();

            var hasFavoriteQuery = favoriteList.Where(x => x.ProductId == product?.Id).FirstOrDefault();

            if(hasFavoriteQuery != null)
            {
                await _favoriteService.DeleteFavoriteAsync(product.Id);
                return Ok("Product favorilerden çıkarıldı.");
            }

            var favoriteService = await _favoriteService.AddFavoriteAsync(product.Id, optionId);

            return Ok("Product, favorilere eklendi!");
        }
    }
}
