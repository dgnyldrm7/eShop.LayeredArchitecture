using App.Core.Common.Entities;
using App.Core.Entities.ProductManagment;

namespace App.Core.Entities.Attributes
{
    public class ProductAttributeValue : EntityBase<int>
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public int ProductAttributeId { get; set; }
        public ProductAttribute ProductAttribute { get; set; } = default!;

        public int ProductAttributeOptionId { get; set; }
        public ProductAttributeOption ProductAttributeOption { get; set; } = default!;
    }
}
