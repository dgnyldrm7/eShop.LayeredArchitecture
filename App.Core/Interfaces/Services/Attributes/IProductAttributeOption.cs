using App.Core.Entities.Attributes;

namespace App.Core.Interfaces.Services.Attributes
{
    public interface IProductAttributeOption
    {
        Task<IQueryable<ProductAttributeOption>> GetAttributeOptionQueryableAsync();
        Task<IEnumerable<ProductAttributeOption>> GetAllProductAttributeOptionsAsync();
        Task<ProductAttributeOption?> GetProductAttributeOptionByIdAsync(int id);
        Task AddProductAttributeOptionAsync(ProductAttributeOption productAttributeOption);
        Task UpdateProductAttributeOptionAsync(ProductAttributeOption productAttributeOption);
        Task DeleteProductAttributeOptionAsync(int id);
    }
}
