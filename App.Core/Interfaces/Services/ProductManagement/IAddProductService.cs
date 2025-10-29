using App.Core.DTOs.Attributes;
using App.Core.DTOs.Product;
using _Product = App.Core.Entities.ProductManagment.Product;

namespace App.Core.Interfaces.Services.ProductManagement
{
    public interface IAddProductService
    {
        Task AddAttributeForProduct(_Product product, IEnumerable<ProductSizePriceDto> sizePriceList);
        Task AddProduct(AddProductForAdminDto dto);
    }
}