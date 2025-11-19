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


        [HttpGet("/api/products/{productId}/attributes")]
        public async Task<IActionResult> GetProductAttributes(int productId)
        {
            // Ürünün mevcut seçili attribute option değerleri
            var selectedOptions = await _context.ProductAttributeValues
                .Where(v => v.ProductId == productId)
                .Select(v => v.ProductAttributeOptionId)
                .ToListAsync();

            // Attribute option fiyatları
            var prices = await _context.ProductAttributePrices
                .Where(p => p.ProductId == productId)
                .ToDictionaryAsync(p => p.ProductAttributeOptionId, p => p.Price);

            // Ürünün kategorisini öğren
            var categoryId = await _context.products
                .Where(p => p.Id == productId)
                .Select(p => p.CategoryId)
                .FirstOrDefaultAsync();

            if (categoryId == 0)
                return NotFound("Product not found");

            // Kategoriye ait tüm attributes + options
            var attributeOptions = await _context.ProductAttributes
                .Where(a => a.CategoryId == categoryId)
                .Include(a => a.Options)
                .SelectMany(a => a.Options.Select(o => new {
                    id = o.Id,
                    value = o.Value
                }))
                .ToListAsync();


            return Ok(new
            {
                attributeOptions,
                selectedOptions,
                prices
            });
        }



    }
}
