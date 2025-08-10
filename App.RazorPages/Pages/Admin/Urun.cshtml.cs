using App.Core.DTOs.Attributes;
using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin;

public class UrunModel : PageModel
{
    private readonly IProductService productService;

    private readonly ICategoryService categoryService;

    private readonly IAddProductService addProductService;


    public UrunModel(IProductService productService, ICategoryService categoryService, IAddProductService addProductService)
    {
        this.productService = productService;
        this.categoryService = categoryService;
        this.addProductService = addProductService;
    }

    [BindProperty]
    public Product Product { get; set; } = new();

    public IEnumerable<Product> Products { get; set; }

    public IEnumerable<Category> Categories { get; set; }

    [BindProperty]
    public ProductAttributeDto ProductAttributeDto { get; set; } = new();


    public async Task<IActionResult> OnGetAsync()
    {
        Products = await productService.GetAllProductsAsync() ?? new List<Product>();

        Categories = await categoryService.GetAllCategoriesAsync() ?? new List<Category>();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(ProductAttributeDto productAttributeDto)
    {
        if(!ModelState.IsValid)
        {
            Categories = await categoryService.GetAllCategoriesAsync();

            Products = await productService.GetAllProductsAsync();

            Console.WriteLine("Form Not valid");

            return Page();
        }

        await addProductService.AddProduct(Product, productAttributeDto);

        return RedirectToPage();
    }
}