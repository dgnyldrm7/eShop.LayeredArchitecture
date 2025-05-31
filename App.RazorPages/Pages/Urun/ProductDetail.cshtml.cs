using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Urun
{
    public class ProductDetailModel : PageModel
    {
        public Product Product { get; set; }
        public List<Product> RelatedProducts { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Bu kýsýmda normalde veritabanýndan ürün bilgilerini çekersiniz
            Product = GetProductById(id);

            if (Product == null)
            {
                return NotFound();
            }

            RelatedProducts = GetRelatedProducts(Product.CategoryId, Product.Id);

            return Page();
        }

        private Product GetProductById(int id)
        {
            // Demo data - gerçek uygulamada veritabanýndan çekilecek
            return new Product
            {
                Id = id,
                Name = "Þeffaf Masa Örtüsü",
                ShortDescription = "Interdum a elit vestibulum in potenti urna cursus eu suspendisse adipiscing adipiscing quam ullamcorper a diam nam euismod adipiscing eleifend adipiscing odio.",
                FullDescription = "<p>Elegantly designed white shoes collection that combines comfort with style. Made from premium materials, these shoes are perfect for both casual and formal occasions.</p><p>Features include:</p><ul><li>Premium leather construction</li><li>Comfortable cushioned sole</li><li>Breathable lining</li><li>Durable rubber outsole</li><li>Available in multiple sizes</li></ul>",
                MainImage = "https://cdn.dsmcdn.com/mnresize/170/247/ty408/product/media/images/20220426/9/98163712/459195352/1/1_org_zoom.jpg",
                Images = new List<string>
                {
                    "https://cdn.dsmcdn.com/mnresize/170/247/ty408/product/media/images/20220426/9/98163712/459195352/1/1_org_zoom.jpg",
                    "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product6_2.jpg",
                    "https://cdn.dsmcdn.com/mnresize/1200/1800/ty408/product/media/images/20220426/9/98163712/459195352/1/1_org_zoom.jpg",
                    "https://woodmart.xtemos.com/wp-content/uploads/2017/04/minimalism-product6.jpg"
                },
                OriginalPrice = 159.00m,
                SalePrice = 139.00m,
                IsOnSale = false,
                CategoryId = 1,
                CategoryName = "Minimalism",
                CategorySlug = "minimalism",
                SKU = "SWC-001",
                StockQuantity = 50,
                Rating = 4,
                ReviewCount = 23,
                HasVariants = true,
                Sizes = new List<string> { "100x140", "100x120", "100x180", "60x80", "90x90", "90x120", "120x60", "70x70" },
                Colors = new List<ProductColor>
                {
                    new ProductColor { Name = "White", Value = "#FFFFFF" },
                    new ProductColor { Name = "Black", Value = "#000000" },
                    new ProductColor { Name = "Gray", Value = "#808080" }
                },
                Tags = new List<string> { "shoes", "minimalist", "comfortable", "premium" },
                Specifications = new Dictionary<string, string>
                {
                    { "Material", "Premium Leather" },
                    { "Sole", "Rubber" },
                    { "Lining", "Breathable Fabric" },
                    { "Weight", "350g" },
                    { "Origin", "Made in Italy" },
                    { "Care Instructions", "Clean with damp cloth" }
                }
            };
        }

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
    }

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
}
