using App.Core.Entities.ProductManagment;
using App.Core.DTOs.Product;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.ProductManagement;
public interface IProductService
{
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task AddProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(int id);
    Task<IEnumerable<HotDealProductDto>> GetHotDealProductsAsync(int take = 20);
}
