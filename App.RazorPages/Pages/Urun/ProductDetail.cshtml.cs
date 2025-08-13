using App.Core.DTOs.Attributes;
using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Pages.Urun
{
    public class ProductDetailModel : PageModel
    {

        private readonly IProductService productService;
        private readonly IProductAttributeValue productAttributeValue;
        private readonly IProductAttributeOption productAttributeOption;
        private readonly ICategoryService categoryService;
        private readonly ICartService cartService;

        public ProductDetailModel(IProductService productService, IProductAttributeValue productAttributeValue, IProductAttributeOption productAttributeOption, ICategoryService categoryService, ICartService cartService)
        {
            this.productService = productService;
            this.productAttributeValue = productAttributeValue;
            this.productAttributeOption = productAttributeOption;
            this.categoryService = categoryService;
            this.cartService = cartService;
        }

        public Product Product { get; set; }
        public string CategoryName { get; set; } = default!;
        public List<ProductSizeDto> ProductSizes { get; set; } = new();
        public List<string> ProductPhotos { get; set; }


        public async Task<IActionResult> OnGetAsync(int id)
        {
            await GetProduct(id);

            var productQuery = await productService.GetQueryableProductAsync();

            var urls = await productQuery!
                .Where(p => p.Id == id)
                .SelectMany(p => p.ProductPhotos!.Select(photo => photo.Url))
                .ToListAsync();

            ProductPhotos = urls;



            return Page();
        }


        //Sepete ekleme modülünü eklicez!
        public async Task<IActionResult> OnPostAsync()
        {

            return Page();
        }



        public async Task GetProduct(int productId)
        {
            var product = await productService.GetProductByIdAsync(productId);                 

            if (product == null)
            {
                throw new Exception("Böyle bir ürün bulunamadý!");
            }

            var productQuery = await productService.GetQueryableProductAsync();

            var urls = await productQuery!
                .Where(p => p.Id == productId)
                .SelectMany(p => p.ProductPhotos!.Select(photo => photo.Url))
                .ToListAsync();


            Product = product!;

            ProductPhotos = urls; //BURASI ÝYÝLEÞTÝRÝLEBÝLÝR!

            await GetProductSizeAttribute(product.Id);

            var category = await categoryService.GetCategoryByIdAsync(product.CategoryId);

            CategoryName = category.Name;
        }



        public async Task GetProductSizeAttribute(int productId)
        {
            var productAttributeValueQuery = await productAttributeValue.GetProductAttributeValueQueryableAsync();

            var productAttributeValues = productAttributeValueQuery
                .Where(x => x.ProductId == productId)
                .Include(x => x.ProductAttributeOption)
                .ToList();

            ProductSizes = productAttributeValues
                .Select(x => new ProductSizeDto
                {
                    Id = x.ProductAttributeOption.Id,
                    Value = x.ProductAttributeOption.Value
                })
                .ToList();
        }



    }
}
