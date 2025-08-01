using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.ProductManagement;
using App.RazorPages.Pages.Admin.Shared.Slug;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin;

public class UrunModel : PageModel
{
    private readonly IProductService productService;

    private readonly ICategoryService categoryService;

    public UrunModel(IProductService productService, ICategoryService categoryService)
    {
        this.productService = productService;
        this.categoryService = categoryService;
    }

    public IEnumerable<Product> Products { get; set; }
    public IEnumerable<Category> Categories { get; set; }

    [BindProperty]
    public IFormFile? FirstPhotoFile { get; set; }



    //Ürün ekleme, Silme ve güncelleme iþlemleri yapýlacak burada!

    public async Task<IActionResult> OnGetAsync()
    {
        Products = await productService.GetAllProductsAsync();

        Categories = await categoryService.GetAllCategoriesAsync();

        return Page();
    }


    public async Task<IActionResult> OnPostAddAsync()
    {
        var form = Request.Form;

        var generator = new GenerateSlug();

        string name = form["Name"];

        var product = new Product
        {
            Name = name,
            BranName = form["BranName"],
            CategoryId = int.Parse(form["CategoryId"]),
            Stock = int.Parse(form["Stock"]),
            RegularPrice = decimal.Parse(form["RegularPrice"]),
            DiscountPrice = decimal.TryParse(form["DiscountPrice"], out var dp) ? dp : 0,
            Description = form["Description"],
            IsActive = form["IsActive"] == "on",
            IsShippingFree = bool.Parse(form["IsShippingFree"]),
            FirstPhotoUrl = "test",
            Slug = generator.SlugForProduct(name)
        };

        await productService.AddProductAsync(product);
        return RedirectToPage();
    }
}
