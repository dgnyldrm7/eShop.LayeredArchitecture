using App.Core.Entities.Attributes;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.UnitOfWork;

namespace App.Services.Services.Attributes
{
    public class ProductAttributeOptionService : IProductAttributeOption
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductAttributeOptionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task AddProductAttributeOptionAsync(ProductAttributeOption productAttributeOption)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAttributeOptionAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ProductAttributeOption>> GetAllProductAttributeOptionsAsync()
        {
            throw new NotImplementedException();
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
