using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace App.RazorPages.Pages.Urun
{
    public class ProductDetailModel : PageModel
    {

        private readonly IProductService productService;
        private readonly IProductAttributeValue productAttributeValue;
        private readonly IProductAttributeOption productAttributeOption;
        private readonly ICategoryService categoryService;

        public ProductDetailModel(IProductService productService, IProductAttributeValue productAttributeValue, IProductAttributeOption productAttributeOption, ICategoryService categoryService)
        {
            this.productService = productService;
            this.productAttributeValue = productAttributeValue;
            this.productAttributeOption = productAttributeOption;
            this.categoryService = categoryService;
        }

        public Product Product { get; set; }
        public string CategoryName { get; set; } = default!;
        public List<string> ProductSizes { get; set; }


        public async Task<IActionResult> OnGetAsync(int id)
        {
            await GetProduct(id);


            return Page();
        }



        public async Task GetProduct(int productId)
        {
            var product = await productService.GetProductByIdAsync(productId);

            if (product == null)
            {
                throw new Exception("Böyle bir ürün bulunamadý!");
            }

            Product = product;

            await GetProductSizeAttribute(product.Id);

            var category = await categoryService.GetCategoryByIdAsync(product.CategoryId);

            CategoryName = category.Name;
        }



        public async Task GetProductSizeAttribute(int productId)
        {
            ProductSizes = new List<string>();

            var productAttributeValueQuery = await productAttributeValue
                .GetProductAttributeValueQueryableAsync();

            var productAttributeValues = productAttributeValueQuery
                .Where(x => x.ProductId == productId)
                .Include(x => x.ProductAttributeOption)
                .ToList();

            var values = productAttributeValues
                .Select(x => x.ProductAttributeOption.Value)
                .ToList();

            foreach (var value in values)
            {
                ProductSizes.Add(value);
            }
        }




        /*
        private Product GetProductById(int id)
        {
        }
        */

        /*
        private List<Product> GetRelatedProducts(int categoryId, int currentProductId)
        {
            // Demo data - gerçek uygulamada veritabanýndan çekilecek
            return new List<Product>
            {
                new Product
                {
                    Id = 2,
                    Name = "Slatea suspendisse",
                    MainImage = "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product1.jpg",
                    OriginalPrice = 429.00m,
                    SalePrice = 389.00m,
                    IsOnSale = true,
                    CategoryName = "Lighting"
                },
                new Product
                {
                    Id = 3,
                    Name = "Dolor ad hac torquent",
                    MainImage = "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product2.jpg",
                    OriginalPrice = 225.00m,
                    IsOnSale = false,
                    CategoryName = "Clocks"
                },
                new Product
                {
                    Id = 4,
                    Name = "Hanging lamp berlingo",
                    MainImage = "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product3.jpg",
                    OriginalPrice = 250.00m,
                    SalePrice = 199.00m,
                    IsOnSale = true,
                    CategoryName = "Lighting"
                },
                new Product
                {
                    Id = 5,
                    Name = "Minimalist Brown Back",
                    MainImage = "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product4.jpg",
                    OriginalPrice = 159.00m,
                    IsOnSale = false,
                    CategoryName = "Minimalism"
                },
                new Product
                {
                    Id = 6,
                    Name = "Black Money Holder 2017",
                    MainImage = "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product5.jpg",
                    OriginalPrice = 159.00m,
                    IsOnSale = false,
                    CategoryName = "Minimalism"
                },
                new Product
                {
                    Id = 7,
                    Name = "One Plus 3 Premium",
                    MainImage = "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product7.jpg",
                    OriginalPrice = 159.00m,
                    IsOnSale = false,
                    CategoryName = "Minimalism"
                },
                new Product
                {
                    Id = 8,
                    Name = "White iPhone 7 Case",
                    MainImage = "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product8.jpg",
                    OriginalPrice = 159.00m,
                    IsOnSale = false,
                    CategoryName = "Minimalism"
                },
                new Product
                {
                    Id = 9,
                    Name = "Stylish Brand Watches",
                    MainImage = "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product9.jpg",
                    OriginalPrice = 159.00m,
                    IsOnSale = false,
                    CategoryName = "Minimalism"
                }
            };
        }

        */
    }


    /*
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public string MainImage { get; set; }
        public List<string> Images { get; set; } = new List<string>();
        public decimal OriginalPrice { get; set; }
        public decimal SalePrice { get; set; }
        public bool IsOnSale { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategorySlug { get; set; }
        public string SKU { get; set; }
        public int StockQuantity { get; set; }
        public int Rating { get; set; }
        public int ReviewCount { get; set; }
        public bool HasVariants { get; set; }
        public List<string> Sizes { get; set; } = new List<string>();
        public List<ProductColor> Colors { get; set; } = new List<ProductColor>();
        public List<string> Tags { get; set; } = new List<string>();
        public Dictionary<string, string> Specifications { get; set; } = new Dictionary<string, string>();
    }

    public class ProductColor
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    */
}
