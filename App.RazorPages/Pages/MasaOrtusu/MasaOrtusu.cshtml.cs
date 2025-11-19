using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.ProductManagement;
using App.RazorPages.Viewmodels;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.MasaOrtusu
{
    public class MasaOrtusuModel : PageModel
    {
        private readonly IProductService productService;
        private readonly ICategoryService categoryService;

        public MasaOrtusuModel(IProductService productService, ICategoryService categoryService)
        {
            this.productService = productService;
            this.categoryService = categoryService;
        }

        public List<ProductViewModel> Products { get; set; } = new();

        public async Task OnGet()
        {
            var allProducts = await productService.GetAllProductsAsync();
            var allCategories = await categoryService.GetAllCategoriesAsync();

            var category = allCategories.FirstOrDefault(x => x.Name == "Tekstil");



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
                    Slug = product.Slug,
                    OldPrice = product.RegularPrice,
                    Price = product.DiscountPrice,
                    IsOutOfStock = product.Stock <= 0,
                    IsNew = product.CreatedAt.HasValue && (DateTime.UtcNow - product.CreatedAt.Value).TotalDays <= 30,
                    Stock = product.Stock,
                    IsOnSale = product.IsActive,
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
