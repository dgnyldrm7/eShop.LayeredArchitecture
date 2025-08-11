using App.Core.Entities.Attributes;

namespace App.Core.Interfaces.Services.Attributes
{
    public interface IProductAttributeValue
    {
        Task<IQueryable<ProductAttributeValue>> GetProductAttributeValueQueryableAsync();
        Task<IEnumerable<ProductAttributeValue>> GetAllProductAttributeValuesAsync();
        Task<ProductAttributeValue?> GetProductAttributeValueByIdAsync(int id);
        Task AddProductAttributeValueAsync(ProductAttributeValue productAttributeValue);
        Task UpdateProductAttributeValueAsync(ProductAttributeValue productAttributeValue);
        Task DeleteProductAttributeValueAsync(int id);
    }
}
