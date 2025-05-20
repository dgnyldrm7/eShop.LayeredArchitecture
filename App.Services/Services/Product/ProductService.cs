using App.Core.Entities.ProductManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Result;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.Product
{
    public class ProductService : IProductService
    {
        private readonly ILogger<ProductService> _logger;
        private readonly IGenericRepository<Core.Entities.ProductManagment.Product> _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(
            IGenericRepository<Core.Entities.ProductManagment.Product> productRepository,
            ILogger<ProductService> logger,
            IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Core.Entities.ProductManagment.Product>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return products;
        }

        public async Task<Core.Entities.ProductManagment.Product?> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task AddProductAsync(Core.Entities.ProductManagment.Product product)
        {
            _productRepository.Add(product);

            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateProductAsync(Core.Entities.ProductManagment.Product product)
        {
            _productRepository.Update(product);

            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteProductAsync(int id)
        {
            _productRepository.Delete(id);

            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}