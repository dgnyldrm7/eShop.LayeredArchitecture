using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace App.RazorPages.Controllers
{
    [Route("sitemap.xml")]
    public class SitemapController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public SitemapController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Generate()
        {
            XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
            XNamespace img = "http://www.google.com/schemas/sitemap-image/1.1";

            var urlset = new XElement(ns + "urlset",
                new XAttribute(XNamespace.Xmlns + "image", img)
            );

            // =======================================
            // 1) ANA SAYFA
            // =======================================
            urlset.Add(
                GenerateUrlNode(ns, img, "https://morlido.com/", "daily", "1.0", null)
            );

            // =======================================
            // 2) KATEGORİLER
            // =======================================
            var categories = await _categoryService.GetAllCategoriesAsync();

            foreach (var cat in categories)
            {
                if(cat.Slug != "tekstil")
                {
                    urlset.Add(
                        GenerateUrlNode(
                            ns, img,
                            $"https://morlido.com/{cat.Slug}",
                            "weekly",
                            "0.8",
                            null
                        )
                    );
                }

            }

            // =======================================
            // 3) ÜRÜNLER (Sadece FirstPhotoUrl)
            // =======================================
            var products = await _productService.GetAllProductsAsync();

            foreach (var p in products)
            {
                var images = new List<dynamic>
                {
                    new {
                        Url = p.FirstPhotoUrl.StartsWith("http")
                              ? p.FirstPhotoUrl
                              : $"https://morlido.com{p.FirstPhotoUrl}"
                        ,
                        Title = p.Name,
                        Caption = p.Description
                    }
                };

                urlset.Add(
                    GenerateUrlNode(
                        ns, img,
                        $"https://morlido.com/{p.Slug}",
                        "weekly",
                        "0.9",
                        images
                    )
                );
            }

            // =======================================
            // 4) STATİK SAYFALAR
            // =======================================
            var staticPages = new List<string>
            {
                "hakkimizda",
                "mesafeli-satis-sozlesmesi",
                "iletisim",
                "teslimat-ve-iade-sartlari",
                "gizlilik-sozlesmesi",
                "siparis-takibi"
            };

            foreach (var page in staticPages)
            {
                urlset.Add(
                    GenerateUrlNode(
                        ns, img,
                        $"https://morlido.com/{page}",
                        "monthly",
                        "0.5",
                        null
                    )
                );
            }

            var xml = new XDocument(urlset);
            return Content(xml.ToString(), "application/xml");
        }

        private XElement GenerateUrlNode(
            XNamespace ns,
            XNamespace img,
            string loc,
            string freq,
            string priority,
            List<dynamic>? images
        )
        {
            var url = new XElement(ns + "url",
                new XElement(ns + "loc", loc),
                new XElement(ns + "changefreq", freq),
                new XElement(ns + "priority", priority),
                new XElement(ns + "lastmod", DateTime.UtcNow.ToString("yyyy-MM-dd"))
            );

            if (images != null)
            {
                foreach (var image in images)
                {
                    url.Add(
                        new XElement(img + "image",
                            new XElement(img + "loc", image.Url),
                            new XElement(img + "title", image.Title ?? ""),
                            new XElement(img + "caption", image.Caption ?? "")
                        )
                    );
                }
            }

            return url;
        }
    }
}
