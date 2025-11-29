using App.Core.DTOs.Product;
using App.Core.Entities.ProductManagment;

namespace App.Core.Interfaces.Services.ProductManagement;
public interface IProductService
{
    Task<IQueryable<Product>> GetQueryableProductAsync();
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<Product?> GetProductBySlugAsync(string slug);


    //Ürünün aktif mi pasif mi kararını vermeye yarar!
    Task UpdateProductAsync(Product product);


    //Ürünün tüm özelliklerini günceller!
    Task UpdateProductAllFeatureAsync(UpdateAllProductFeatureDto dto, int productId);

    //8 li çekelim
    Task<IEnumerable<AllProductDto>> GetPagedProductsAsync(int page, int pageSize);

    //Yüklenme efektli! category e göre ürün çekme!
    Task<(IEnumerable<AllProductDto>, int totalCount)> GetProductsWithCategoryAsync(string categorySlug, int page, int pageSize);
    
    //Yüklenme efektine göre ürün çekme
    Task<(IEnumerable<AllProductDto>, int totalCount)> GetProductsWithLoadAsync(int page, int pageSize);



    Task AddProductAsync(Product product);
    Task DeleteProductAsync(int id);
    Task<IEnumerable<HotDealProductDto>> GetHotDealProductsAsync(int take = 20);
    Task<IEnumerable<AllProductDto>> GetAllProductsForViewComponentAsync(int take = 4);
    Task<IEnumerable<AllProductDto>> GetFourProductForBannerViewComponent(int take = 4);
    Task<IEnumerable<AllProductDto>> SearchProductsAsync(string keyword);
}
