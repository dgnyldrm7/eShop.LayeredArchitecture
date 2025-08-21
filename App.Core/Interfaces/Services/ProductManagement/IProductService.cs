using App.Core.DTOs.Product;
using App.Core.Entities.ProductManagment;

namespace App.Core.Interfaces.Services.ProductManagement;
public interface IProductService
{
    Task<IQueryable<Product>> GetQueryableProductAsync();
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<Product?> GetProductBySlugAsync(string slug);
    Task UpdateProductAsync(Product product);
    Task AddProductAsync(Product product);
    Task DeleteProductAsync(int id);
    Task<IEnumerable<HotDealProductDto>> GetHotDealProductsAsync(int take = 20);
    Task<IEnumerable<AllProductDto>> GetAllProductsForViewComponentAsync(int take = 4);
    Task<IEnumerable<AllProductDto>> GetFourProductForBannerViewComponent(int take = 4);
    Task<IEnumerable<AllProductDto>> SearchProductsAsync(string keyword);
}
