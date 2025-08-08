using App.Core.Entities.Attributes;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.UnitOfWork;

namespace App.Services.Services.Attributes
{
    public class ProductAttributeService : IProductAttribute
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductAttributeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task AddProductAttributeAsync(ProductAttribute productAttribute)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAttributeAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ProductAttribute>> GetAllProductAttributesAsync()
        {
            throw new NotImplementedException();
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
