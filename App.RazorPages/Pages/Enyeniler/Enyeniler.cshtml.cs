using App.Core.Interfaces.Services.ProductManagement;
using App.RazorPages.Viewmodels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Enyeniler
{
    public class EnyenilerModel : PageModel
    {
        private readonly IProductService productService;
        private readonly ICategoryService categoryService;

        public EnyenilerModel(IProductService productService, ICategoryService categoryService)
        {
            this.productService = productService;
            this.categoryService = categoryService;
        }

        public List<ProductViewModel> Products { get; set; } = new();

        public async Task OnGet()
        {
            var allProducts = await productService.GetAllProductsAsync();


            if (allProducts != null)
            {
                var filtered = allProducts.OrderByDescending(x => x.CreatedAt)
                    .ToList();

                Products = filtered.Where(x => x.IsActive).Select(product => new ProductViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    ProductUrl = product.FirstPhotoUrl,
                    Slug = product.Slug,
                    OldPrice = product.RegularPrice,
                    Price = product.DiscountPrice,
                    IsOutOfStock = product.Stock <= 0,
                    IsNew = product.CreatedAt.HasValue && (DateTime.UtcNow - product.CreatedAt.Value).TotalDays <= 30,
                    Stock = product.Stock,
                    IsOnSale = product.IsActive
                }).ToList();

                TempData["NotProducts"] = Products.Any() ? "false" : "true";
            }
            else
            {
                TempData["NotProducts"] = "true";
                Products = new List<ProductViewModel>();
            }
        }
    }
}
