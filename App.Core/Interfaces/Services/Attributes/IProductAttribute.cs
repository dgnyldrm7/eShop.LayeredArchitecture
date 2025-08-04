using App.Core.Entities.Attributes;

namespace App.Core.Interfaces.Services.Attributes
{
    public interface IProductAttribute
    {
        Task<IEnumerable<ProductAttribute>> GetAllProductAttributesAsync();
        Task<ProductAttribute?> GetProductAttributeByIdAsync(int id);
        Task AddProductAttributeAsync(ProductAttribute productAttribute);
        Task UpdateProductAttributeAsync(ProductAttribute productAttribute);
        Task DeleteProductAttributeAsync(int id);
    }
}