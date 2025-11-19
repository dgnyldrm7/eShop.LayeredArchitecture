using App.Core.Interfaces.Services.ProductManagement;
using App.RazorPages.Viewmodels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.OdaKokusu
{
    public class OdaKokusuModel : PageModel
    {
        private readonly IProductService productService;
        private readonly ICategoryService categoryService;

        public OdaKokusuModel(IProductService productService, ICategoryService categoryService)
        {
            this.productService = productService;
            this.categoryService = categoryService;
        }

        public List<ProductViewModel> Products { get; set; } = new();

        public async Task OnGet()
        {
            var allProducts = await productService.GetAllProductsAsync();
            var allCategories = await categoryService.GetAllCategoriesAsync();

            var category = allCategories.FirstOrDefault(x => x.Name == "Oda Kokusu");



            if (category != null)
            {
                var filtered = allProducts
                    .Where(x => x.CategoryId == category.Id)
                    .ToList();

                Products = filtered.Where(x => x.IsActive).Select(product => new ProductViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    ProductUrl = product.FirstPhotoUrl,
                    OldPrice = product.RegularPrice,
                    Slug = product.Slug,
                    Price = product.DiscountPrice,
                    IsOutOfStock = product.Stock <= 0,
                    IsNew = product.CreatedAt.HasValue && (DateTime.UtcNow - product.CreatedAt.Value).TotalDays <= 30,
                    Stock = product.Stock,
                    Category = allCategories.FirstOrDefault(c => c.Id == product.CategoryId)?.Name // <-- BURAYI EKLE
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
