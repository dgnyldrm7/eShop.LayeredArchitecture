using App.Core.Interfaces.Services.Attributes;
using App.Persistance.DbContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Controllers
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


        [HttpGet("/api/products/option-info/{optionId}")]
        public async Task<IActionResult> GetOptionInfo(int optionId)
        {
            var result = await _context.ProductAttributeOptions
                .Where(o => o.Id == optionId)
                .Include(o => o.ProductAttribute)
                .Select(o => new {
                    attributeName = o.ProductAttribute.Name,
                    optionValue = o.Value
                })
                .FirstOrDefaultAsync();

            if (result == null)
                return NotFound();

            return Ok(result);
        }




        [HttpGet("/api/products/detail/{productId}")]
        public async Task<IActionResult> GetProductDetail(int productId)
        {
            // 1) ÜRÜNÜ TEK BAŞINA ÇEK
            var p = await _context.products
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == productId && x.IsActive);

            if (p == null)
            {
                var message = new
                {
                    message = "Product not found!"
                };

                return Ok(message);
            }


            // 2) ÜRÜN RESİMLERİ
            var images = await _context.productPhotos
                .Where(pp => pp.ProductId == productId)
                .Select(pp => pp.Url)
                .ToListAsync();

            // 3) ÜRÜNÜN SEÇİLİ VARIANTLARI
            var selectedOptions = await _context.ProductAttributeValues
                .Where(v => v.ProductId == productId)
                .Select(v => v.ProductAttributeOptionId)
                .ToListAsync();

            // 4) TÜM DATAYI TEK JSON'DA TOPLA
            var result = new
            {
                id = p.Id,
                slug = p.Slug,
                name = p.Name,
                description = p.Description,
                categoryId = p.CategoryId,
                categoryName = p.Category!.Name,
                price = p.RegularPrice,
                discountPrice = p.DiscountPrice,
                stock = p.Stock,
                mainPhoto = p.FirstPhotoUrl,
                images,
                selectedOptions,
            };

            return Ok(result);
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
