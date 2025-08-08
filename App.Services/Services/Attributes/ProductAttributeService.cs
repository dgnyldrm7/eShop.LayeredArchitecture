using App.Core.Entities.Attributes;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.UnitOfWork;

namespace App.Services.Services.Attributes
{
    public class ProductAttributeService : IProductAttribute
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<ProductAttribute> _productAttributeRepository;

        public ProductAttributeService(IUnitOfWork unitOfWork, IGenericRepository<ProductAttribute> productAttributeRepository)
        {
            _unitOfWork = unitOfWork;
            _productAttributeRepository = productAttributeRepository;
        }

        public async Task AddProductAttributeAsync(ProductAttribute productAttribute)
        {
            _productAttributeRepository.Add(productAttribute);

            await _unitOfWork.SaveChangesAsync();
        }

        public Task DeleteProductAttributeAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ProductAttribute>> GetAllProductAttributesAsync()
        {
            return await _productAttributeRepository.GetAllAsync();
        }

        public Task<ProductAttribute?> GetProductAttributeByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAttributeAsync(ProductAttribute productAttribute)
        {
            throw new NotImplementedException();
        }
    }
}
