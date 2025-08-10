using App.Core.DTOs.Attributes;
using _Product = App.Core.Entities.ProductManagment.Product;

namespace App.Core.Interfaces.Services.ProductManagement
{
    public interface IAddProductService
    {
        Task AddAttributeForProduct(_Product product, int productAttributeId, IEnumerable<string>? sizes);
        Task Add(_Product product, ProductAttributeDto attribute);
    }
}
