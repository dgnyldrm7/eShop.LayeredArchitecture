using App.Core.Entities.Attributes;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.UnitOfWork;

namespace App.Services.Services.Attributes
{
    public class ProductAttributeOptionService : IProductAttributeOption
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<ProductAttributeOption> _productAttributeOptionRepository;

        public ProductAttributeOptionService(IUnitOfWork unitOfWork, IGenericRepository<ProductAttributeOption> productAttributeOptionRepository)
        {
            _unitOfWork = unitOfWork;
            _productAttributeOptionRepository = productAttributeOptionRepository;
        }

        public async Task AddProductAttributeOptionAsync(ProductAttributeOption productAttributeOption)
        {
            _productAttributeOptionRepository.Add(productAttributeOption);
        }

        public Task DeleteProductAttributeOptionAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ProductAttributeOption>> GetAllProductAttributeOptionsAsync()
        {
            var result = await _productAttributeOptionRepository.GetAllAsync();

            return result;
        }

        public async Task<IQueryable<ProductAttributeOption>> GetAttributeOptionQueryableAsync()
        {
            return await _productAttributeOptionRepository.GetQueryable();
        }

        public Task<ProductAttributeOption?> GetProductAttributeOptionByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAttributeOptionAsync(ProductAttributeOption productAttributeOption)
        {
            throw new NotImplementedException();
        }
    }
}
