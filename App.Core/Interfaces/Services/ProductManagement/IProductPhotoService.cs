using App.Core.Entities.ProductManagment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.ProductManagement
{
    public interface IProductPhotoService
    {
        Task<IEnumerable<ProductPhoto>> GetAllProductPhotosAsync();
        Task<ProductPhoto?> GetProductPhotoByIdAsync(int id);
        Task AddProductPhotoAsync(ProductPhoto productPhoto);
        Task UpdateProductPhotoAsync(ProductPhoto productPhoto);
        Task DeleteProductPhotoAsync(int id);
    }
}
