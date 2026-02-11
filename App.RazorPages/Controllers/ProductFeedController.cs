using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace App.RazorPages.Controllers
{
    [Route("product-feed.xml")]
    public class ProductFeedController : Controller
    {
        private readonly IProductService _productService;

        public ProductFeedController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Generate()
        {
            XNamespace g = "http://base.google.com/ns/1.0";

            var products = await _productService.GetAllProductsAsync();



            var rss = new XElement("rss",
                new XAttribute("version", "2.0"),
                new XAttribute(XNamespace.Xmlns + "g", g),
                new XElement("channel",
                    new XElement("title", "Morlido Ürün Feed"),
                    new XElement("link", "https://morlido.com"),
                    new XElement("description", "Morlido Google Shopping Ürün Akışı"),

                    from p in products
                    select new XElement("item",
                        new XElement(g + "id", p.Id),
                        new XElement(g + "title", p.Name),
                        new XElement(g + "description", p.Description ?? p.Name),
                        new XElement("link", $"https://morlido.com/{p.Slug}"),

                        new XElement(g + "image_link",
                            p.FirstPhotoUrl.StartsWith("http")
                                ? p.FirstPhotoUrl
                                : $"https://morlido.com{p.FirstPhotoUrl}"
                        ),

                        new XElement(g + "price", $"{p.DiscountPrice:0.00} TRY"),
                        new XElement(g + "availability", p.Stock > 0 ? "in stock" : "out of stock"),
                        new XElement(g + "condition", "new"),
                        new XElement(g + "brand", "Morlido")
                    )
                )
            );

            return Content(rss.ToString(), "application/xml");
        }
    }
}
