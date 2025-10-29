using App.Core.Entities.Attributes;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace App.Services.Services.Attributes
{
    public class ProductPriceService : IProductPriceService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IGenericRepository<ProductAttributePrice> _productAttributePriceRepository;

        public ProductPriceService(IUnitOfWork unitOfWork, IGenericRepository<ProductAttributePrice> productAttributePriceRepository)
        {
            this.unitOfWork = unitOfWork;
            _productAttributePriceRepository = productAttributePriceRepository;
        }

        public async Task<decimal?> GetPriceAsync(int productId, int? optionId)
        {
            var productAttributePricesQuery = await _productAttributePriceRepository.GetQueryable();

            var price = await productAttributePricesQuery
                .Where(x => x.ProductId == productId && x.ProductAttributeOptionId == optionId)
                .Select(x => x.Price)
                .FirstOrDefaultAsync();

            return price;                
        }

        public async Task<IQueryable<ProductAttributePrice>> GetProductPriceQueryableAsync()
        {
            return await _productAttributePriceRepository.GetQueryable();
        }


        public async Task AddProductPriceAsync(ProductAttributePrice productAttributePrice)
        {
            _productAttributePriceRepository.Add(productAttributePrice);
        }
    }
}
