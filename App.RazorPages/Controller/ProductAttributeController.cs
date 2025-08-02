using App.Persistance.DbContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductAttributeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductAttributeController(AppDbContext context)
        {
            _context = context;
        }


        //Sonrasında temiz kod yazılarak işlem yapılması lazım! ŞİMDİLİK BURASI BÖYLE KALSIN!
        [HttpGet("{categoryId}")]
        public async Task<IActionResult> GetAttributesByCategory(int categoryId)
        {
            var attributes = await _context.ProductAttributes
                .Where(a => a.CategoryId == categoryId)
                .Include(a => a.Options)
                .Select(a => new {
                    id = a.Id,
                    name = a.Name,
                    options = a.Options.Select(o => new {
                        id = o.Id,
                        value = o.Value
                    })
                }).ToListAsync();

            return Ok(attributes);
        }
    }
}
