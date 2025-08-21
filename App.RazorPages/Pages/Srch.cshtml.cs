using App.Core.DTOs.Product;
using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    public class SrchModel : PageModel
    {
        private readonly IProductService productService;

        public SrchModel(IProductService productService)
        {
            this.productService = productService;
        }

        public string Query { get; set; }
        public IEnumerable<AllProductDto> Results { get; set; } = new List<AllProductDto>();

        public async Task OnGet(string q)
        {
            Query = q;

            if (!string.IsNullOrWhiteSpace(q))
            {
                Results = await productService.SearchProductsAsync(Query);
            }
        }
    }
}
