using App.Core.Entities.Attributes;
using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.ProductManagement;
using App.RazorPages.Pages.Admin.Shared.Slug;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Pages.Admin;

public class UrunModel : PageModel
{
    private readonly IProductService productService;

    private readonly ICategoryService categoryService;

    private readonly DbContext dbContext;

    public UrunModel(IProductService productService, ICategoryService categoryService, DbContext dbContext)
    {
        this.productService = productService;
        this.categoryService = categoryService;
        this.dbContext = dbContext;
    }

    public IEnumerable<Product> Products { get; set; }
    public IEnumerable<Category> Categories { get; set; }
    public List<ProductAttribute> ProductAttributes { get; set; }

    [BindProperty]
    public ProductInputModel Input { get; set; }

    [BindProperty]
    public Dictionary<int, int> SelectedAttributes { get; set; } = new();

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



public class ProductInputModel
{
    public string Name { get; set; }
    public string BranName { get; set; }
    public int CategoryId { get; set; }
    public int Stock { get; set; }
    public decimal RegularPrice { get; set; }
    public decimal DiscountPrice { get; set; }
    public string Description { get; set; }
    public bool IsShippingFree { get; set; }
    public bool IsActive { get; set; }
    public IFormFile? FirstPhotoFile { get; set; }
}