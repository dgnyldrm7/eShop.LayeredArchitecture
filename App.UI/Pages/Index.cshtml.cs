using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.ProductManagement;
using App.Services.Services.Product;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.UI.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public List<Product>? Products { get; set; }

        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }

        public async Task OnGet()
        {
            var products = await _productService.GetAllProductsAsync();


            Products = products.ToList();
        }
    }
}