using App.Core.DTOs.Product;
using App.Core.Entities.ProductManagment;
using App.Core.Interfaces.Services.ProductManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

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

    public async Task DeleteProductAsync(int id)
    {
        var product = await (await productService.GetQueryableProductAsync())
            .Include(p => p.ProductPhotos)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null) return;

        // 1) Kapak fotoðrafýný sil
        if (!string.IsNullOrWhiteSpace(product.FirstPhotoUrl))
        {
            var coverPath = Path.Combine(_env.WebRootPath, product.FirstPhotoUrl.TrimStart('/'));
            if (System.IO.File.Exists(coverPath))
                System.IO.File.Delete(coverPath);
        }

        // 2) Ýliþkili fotoðraflarý sil
        if (product.ProductPhotos is not null && product.ProductPhotos.Any())
        {
            foreach (var photo in product.ProductPhotos)
            {
                if (!string.IsNullOrWhiteSpace(photo.Url))
                {
                    var photoPath = Path.Combine(_env.WebRootPath, photo.Url.TrimStart('/'));
                    if (System.IO.File.Exists(photoPath))
                        System.IO.File.Delete(photoPath);
                }
            }

            // DB'den fotoðraf kayýtlarýný sil
            await productPhotoService.DeleteProductPhotoAsync(product.Id);
        }

        // 3) Ürünü DB'den sil
        await productService.DeleteProductAsync(product.Id);
    }
}