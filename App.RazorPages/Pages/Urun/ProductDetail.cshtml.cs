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
        private readonly IProductPriceService productPriceService;
        private readonly IProductAttributeValue productAttributeValue;
        private readonly IProductAttributeOption productAttributeOption;
        private readonly ICategoryService categoryService;
        private readonly ICartService cartService;
        private readonly IFavoriteService favoriteService;

        public ProductDetailModel(IProductService productService, IProductAttributeValue productAttributeValue, IProductAttributeOption productAttributeOption, ICategoryService categoryService, ICartService cartService, IProductPriceService productPriceService, IFavoriteService favoriteService)
        {
            this.productService = productService;
            this.productAttributeValue = productAttributeValue;
            this.productAttributeOption = productAttributeOption;
            this.categoryService = categoryService;
            this.cartService = cartService;
            this.productPriceService = productPriceService;
            this.favoriteService = favoriteService;
        }

        public Product Product { get; set; }
        public string CategoryName { get; set; } = default!;
        public List<ProductSizeDto> ProductSizes { get; set; } = new();
        public List<string> ProductPhotos { get; set; }
        public decimal MinProductFiyat { get; set; }


        public async Task<IActionResult> OnGetAsync(string slug)
        {
            await GetProduct(slug);

            var productQuery = await productService.GetQueryableProductAsync();

            var urls = await productQuery!
                .Where(p => p.Slug == slug)
                .SelectMany(p => p.ProductPhotos!.Select(photo => photo.Url))
                .ToListAsync();

            ProductPhotos = urls;



            return Page();
        }


        public async Task<IActionResult> OnPostAsync()
        {

            return Page();
        }



        public async Task GetProduct(string slug)
        {
            var product = await productService.GetProductBySlugAsync(slug);                

            if (product == null)
            {
                throw new Exception("Böyle bir ürün bulunamadý!");
            }

            var productQuery = await productService.GetQueryableProductAsync();

            var urls = await productQuery!
                .Where(p => p.Slug == slug)
                .SelectMany(p => p.ProductPhotos!.Select(photo => photo.Url))
                .ToListAsync();


            Product = product!;

            ProductPhotos = urls; //BURASI ÝYÝLEÞTÝRÝLEBÝLÝR!

            var category = await categoryService.GetCategoryByIdAsync(product.CategoryId);

            CategoryName = category.Name;

            await GetProductSizeAttribute(product.Id);
        }



        public async Task GetProductSizeAttribute(int productId)
        {
            if (CategoryName != "Tekstil") return;

            // Ürüne baðlý attribute deðerleri + ölçü bilgisi
            var productAttributeValues = await (await productAttributeValue.GetProductAttributeValueQueryableAsync())
                .Where(x => x.ProductId == productId)
                .Include(x => x.ProductAttributeOption)
                .ToListAsync();

            // Fiyat bilgileri
            var attributePrices = await (await productPriceService.GetProductPriceQueryableAsync())
                .Where(x => x.ProductId == productId)
                .ToListAsync();

            // Listeyi oluþtur
            ProductSizes = productAttributeValues
                .Where(v => v.ProductAttributeOption != null) // güvenlik
                .Select(v => new ProductSizeDto
                {
                    Id = v.ProductAttributeOption.Id,
                    Value = v.ProductAttributeOption.Value,
                    Price = attributePrices
                        .FirstOrDefault(p => p.ProductAttributeOptionId == v.ProductAttributeOption.Id)?.Price ?? 0m
                })
                .ToList();

            // Etiket fiyatý
            ViewData["StartingPrice"] = ProductSizes.Any()
                ? ProductSizes.Min(x => x.Price)
                : Product.RegularPrice;
        }




    }
}
