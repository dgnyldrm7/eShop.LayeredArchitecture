using App.Core.Entities.Attributes;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.UnitOfWork;
using System.Threading.Tasks;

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

        public async Task AddProductAttributeValueAsync(ProductAttributeValue productAttributeValue)
        {
            _productAttributeValueRepository.Add(productAttributeValue);
        }

        public Task DeleteProductAttributeValueAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ProductAttributeValue>> GetAllProductAttributeValuesAsync()
        {
            return await _productAttributeValueRepository.GetAllAsync();
        }

        public Task<ProductAttributeValue?> GetProductAttributeValueByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAttributeValueAsync(ProductAttributeValue productAttributeValue)
        {
            throw new NotImplementedException();
        }

        public async Task<IQueryable<ProductAttributeValue>> GetProductAttributeValueQueryableAsync()
        {
            var result = await  _productAttributeValueRepository.GetQueryable();

            return result;
        }
    }
}
