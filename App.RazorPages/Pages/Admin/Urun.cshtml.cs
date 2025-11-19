using App.Core.DTOs.Product;
using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin;

[Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
public class UrunModel : PageModel
{
    private readonly IProductService productService;

    private readonly IProductPhotoService productPhotoService;

    private readonly ICategoryService categoryService;

    private readonly IAddProductService addProductService;

    private readonly IWebHostEnvironment _env;



    public UrunModel(IProductService productService, ICategoryService categoryService, IAddProductService addProductService, IProductPhotoService productPhotoService, IWebHostEnvironment env)
    {
        this.productService = productService;
        this.categoryService = categoryService;
        this.addProductService = addProductService;
        this.productPhotoService = productPhotoService;
        _env = env;
    }


    [BindProperty]
    public AddProductForAdminDto AddProductForAdminDto { get; set; }

    //Ürünü komple güncelleme iþlemi!
    [BindProperty]
    public UpdateAllProductFeatureDto UpdateDto { get; set; }

    //Aktif mi pasif mi bunun kararýný veren dto!
    [BindProperty]
    public UpdateProductForAdminDto UpdateProductForAdminDto { get; set; }

    public IEnumerable<Product> Products { get; set; }

    public IEnumerable<Category> Categories { get; set; }


    public async Task<IActionResult> OnGetAsync()
    {
        Products = await productService.GetAllProductsAsync() ?? new List<Product>();

        Categories = await categoryService.GetAllCategoriesAsync() ?? new List<Category>();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if(!ModelState.IsValid)
        {
            Categories = await categoryService.GetAllCategoriesAsync();

            Products = await productService.GetAllProductsAsync();

            Console.WriteLine("Form Not valid");

            foreach(var state in ModelState)
            {
                var key = state.Key;

                var errors = state.Value.Errors;

                foreach(var error in errors)
                {
                    Console.WriteLine($"Field: {key}, error: {error.ErrorMessage}");
                }


            }

            return Page();
        }

        await addProductService.AddProduct(AddProductForAdminDto);

        return RedirectToPage();
    }


    public async Task<IActionResult> OnPostUpdateAsync()
    {
        if (UpdateProductForAdminDto == null || UpdateProductForAdminDto.Id <= 0)
        {
            return BadRequest("Geçersiz ürün ID.");
        }

        var product = await productService.GetProductByIdAsync(UpdateProductForAdminDto.Id);
        if (product == null)
        {
            return NotFound("Ürün bulunamadý.");
        }

        product.IsActive = !product.IsActive;

        await productService.UpdateProductAsync(product);

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditAllAsync()
    {
        if (UpdateDto == null)
            return BadRequest();

        await productService.UpdateProductAllFeatureAsync(UpdateDto, UpdateDto.ProductId);

        return RedirectToPage();
    }



}