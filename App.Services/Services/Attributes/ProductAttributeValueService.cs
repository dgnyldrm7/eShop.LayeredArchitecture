using App.Core.Entities.Attributes;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.UnitOfWork;

namespace App.Services.Services.Attributes
{
    public class ProductAttributeValueService : IProductAttributeValue
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<ProductAttributeValue> _productAttributeValueRepository;

        public ProductAttributeValueService(IUnitOfWork unitOfWork, IGenericRepository<ProductAttributeValue> productAttributeValueRepository)
        {
            _unitOfWork = unitOfWork;
            _productAttributeValueRepository = productAttributeValueRepository;
        }

        public Task AddProductAttributeValueAsync(ProductAttributeValue productAttributeValue)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAttributeValueAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ProductAttributeValue>> GetAllProductAttributeValuesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ProductAttributeValue?> GetProductAttributeValueByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAttributeValueAsync(ProductAttributeValue productAttributeValue)
        {
            throw new NotImplementedException();
        }
    }
}
