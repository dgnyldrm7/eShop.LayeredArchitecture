using App.Core.Entities.ProductManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.Product
{
    public class ProductPhotoService : IProductPhotoService
    {
        private readonly ILogger<ProductPhotoService> _logger;
        private readonly IGenericRepository<ProductPhoto> _productPhotoRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductPhotoService(
            IGenericRepository<ProductPhoto> productPhotoRepository,
            ILogger<ProductPhotoService> logger,
            IUnitOfWork unitOfWork)
        {
            _productPhotoRepository = productPhotoRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ProductPhoto>> GetAllProductPhotosAsync()
        {
            return await _productPhotoRepository.GetAllAsync();
        }


        public async Task<ProductPhoto?> GetProductPhotoByIdAsync(int id)
        {
            return await _productPhotoRepository.GetByIdAsync(id);
        }

        public async Task AddProductPhotoAsync(ProductPhoto productPhoto)
        {
            _productPhotoRepository.Add(productPhoto);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateProductPhotoAsync(ProductPhoto productPhoto)
        {
            _productPhotoRepository.Update(productPhoto);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteProductPhotoAsync(int id)
        {
            _productPhotoRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
