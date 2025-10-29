using App.Core.Entities.Attributes;

namespace App.Core.Interfaces.Services.Attributes
{
    public interface IProductPriceService
    {
        Task<decimal?> GetPriceAsync(int productId, int? optionId);
        Task AddProductPriceAsync(ProductAttributePrice productAttributePrice);
        Task<IQueryable<ProductAttributePrice>> GetProductPriceQueryableAsync();
    }
}