using App.Core.Interfaces.Services.Attributes;
using App.Persistance.DbContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Controller
{
    [ApiController]
    [Route("api/attributes")]
    public class ProductAttributeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IProductPriceService productPriceService;
        public ProductAttributeController(AppDbContext context, IProductPriceService productPriceService)
        {
            _context = context;
            this.productPriceService = productPriceService;
        }

        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetAttributesByCategory(int categoryId)
        {
            var attributes = await _context.ProductAttributes
                .Where(a => a.CategoryId == categoryId)
                .Include(a => a.Options)
                .Select(a => new {
                    id = a.Id,
                    name = a.Name,
                    type = a.Type.ToString(),
                    options = a.Options.Select(o => new {
                        id = o.Id,
                        value = o.Value
                    })
                }).ToListAsync();            

            return Ok(attributes);
        }


        //İlgili product/attribute'un price'ını çekebiliyoruz!
        [HttpGet("get-price")]
        public async Task<IActionResult> GetPrice(int productId, int optionId)
        {
            var price = await productPriceService.GetPriceAsync(productId, optionId);
            if (price == null)
                return NotFound();

            return Ok(new { Price = price });
        }


    }
}
