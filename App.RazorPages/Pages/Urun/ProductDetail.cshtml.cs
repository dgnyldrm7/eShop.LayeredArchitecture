using App.Core.DTOs.Attributes;
using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.RazorPages.Viewmodels;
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
        public bool IsFavorite { get; set; } = false; // Sayfa ilk açılışında favori durumunu tutacak



        public List<ProductViewModel> RecommendedProducts { get; set; } = new();



        public async Task<IActionResult> OnGetAsync(string slug)
        {
            var product = await GetProduct(slug);

            if (product == null)
            {
                // ürün bulunamadı -> 404 döner
                return NotFound();
                // veya custom sayfaya yönlendirme:
                // return Redirect("/404");
            }

            await LoadRecommendedProducts(product); // ← Listeyi yükledik
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                // 1. GetFavoritesQueryableAsync üzerinden sorgulanabilir listeyi alıyoruz
                var favoriteQuery = await favoriteService.GetFavoritesQueryableAsync();

                // 2. Kullanıcının kimliğini alıyoruz
                var userIdString = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                // 3. Veritabanına sadece "Bu kullanıcının bu ürünü var mı?" diye soruyoruz (Çok performanslıdır, tüm listeyi çekmez)
                IsFavorite = await favoriteQuery.AnyAsync(f => f.UserId == userIdString && f.ProductId == product.Id);
            }

            return Page();
        }


        public async Task<IActionResult> OnPostAsync()
        {

            return Page();
        }



        private async Task<Product?> GetProduct(string slug)
        {
            var product = await productService.GetProductBySlugAsync(slug);

            if (product == null)
            {
                return null; // exception yok -> kontrolü OnGetAsync yapacak
            }

            var productQuery = await productService.GetQueryableProductAsync();

            var urls = await productQuery!
                .Where(p => p.Slug == slug)
                .SelectMany(p => p.ProductPhotos!.Select(photo => photo.Url))
                .ToListAsync();


            Product = product!;

            ProductPhotos = urls; //BURASI İYİLEŞTİRİLEBİLİR!

            var category = await categoryService.GetCategoryByIdAsync(product.CategoryId);

            CategoryName = category.Name;

            await GetProductSizeAttribute(product.Id);

            if(!product.IsActive)
            {
                return null;
            }

            return product;
        }



        public async Task GetProductSizeAttribute(int productId)
        {
            if (CategoryName != "Tekstil") return;

            // Ürüne bağlı attribute değerleri + ölçü bilgisi
            var productAttributeValues = await (await productAttributeValue.GetProductAttributeValueQueryableAsync())
                .Where(x => x.ProductId == productId)
                .Include(x => x.ProductAttributeOption)
                .ToListAsync();

            // Fiyat bilgileri
            var attributePrices = await (await productPriceService.GetProductPriceQueryableAsync())
                .Where(x => x.ProductId == productId)
                .ToListAsync();

            // Listeyi oluştur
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

            // Etiket fiyatı
            ViewData["StartingPrice"] = ProductSizes.Any()
                ? ProductSizes.Min(x => x.Price)
                : Product.RegularPrice;
        }





        private async Task LoadRecommendedProducts(Product product)
        {
            var products = await productService.GetAllProductsForViewComponentAsync();

            RecommendedProducts = products
                .Where(x => x.Id != product.Id)
                .Take(4)
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    ImageUrl = p.FirstPhotoUrl,
                    Price = p.DiscountPrice,
                    OldPrice = p.RegularPrice > p.DiscountPrice ? p.RegularPrice : null,
                    IsNew = p.CreatedDate >= DateTime.UtcNow.AddDays(-30),
                    IsOnSale = p.DiscountPrice < p.RegularPrice,
                    IsOutOfStock = p.Stock <= 0,
                    Rating = 5,
                    ProductUrl = $"/{p.Slug}",
                    Category = "All",
                    DiscountPercentage = p.RegularPrice > p.DiscountPrice
                        ? (int?)Math.Round(((p.RegularPrice - p.DiscountPrice) / p.RegularPrice) * 100)
                        : null,
                    Slug = p.Slug
                }).ToList();
        }


    }
}
