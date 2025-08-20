using Microsoft.AspNetCore.Mvc;
using App.RazorPages.Viewmodels;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.DTOs.Product;

namespace App.RazorPages.ViewComponents;

public class HotDealProductsViewComponent : ViewComponent
{
    private readonly IProductService _productService;

    public HotDealProductsViewComponent(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var hotDealProducts = await _productService.GetHotDealProductsAsync(20);

        var productViewModels = hotDealProducts.Select(p => new ProductViewModel
        {
            Id = p.Id,
            Name = p.Name,
            ImageUrl = p.FirstPhotoUrl,
            Price = p.DiscountPrice,
            OldPrice = p.RegularPrice > p.DiscountPrice ? p.RegularPrice : null,
            IsNew = IsNewProduct(p.CreatedDate),
            IsOnSale = p.DiscountPrice < p.RegularPrice,
            IsOutOfStock = p.Stock <= 0,
            Rating = p.AverageRating,
            ProductUrl = $"/Urun/{p.Slug}",
            Category = "All", // Default category since we don't need specific category for hot deals
            DiscountPercentage = CalculateDiscountPercentage(p.RegularPrice, p.DiscountPrice),
            Slug = p.Slug
        }).Take(4).ToList();

        var model = new ProductListViewModel
        {
            SectionTitle = "Kaçırılmayacak Fırsatlar",
            Products = productViewModels
        };

        return View(model);
    }

    private bool IsNewProduct(DateTime createdDate)
    {
        return createdDate >= DateTime.UtcNow.AddDays(-30);
    }

    private int? CalculateDiscountPercentage(decimal regularPrice, decimal discountPrice)
    {
        if (regularPrice <= 0 || discountPrice >= regularPrice)
            return null;

        var percentage = (int)Math.Round(((regularPrice - discountPrice) / regularPrice) * 100);
        return percentage > 0 ? percentage : null;
    }
}