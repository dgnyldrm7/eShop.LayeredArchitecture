using App.Core.Common.Entities;
using App.Core.Entities.ProductManagment;
using App.Core.Enums.Product;

namespace App.Core.Entities.Attributes
{
    public class ProductAttribute : EntityBase<int>
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = default!;
        public AttributeType Type { get; set; } // Enum: Text, Number, Select, MultiSelect, etc.

        public Category? Category { get; set; }
        public List<ProductAttributeOption>? Options { get; set; }
        public List<ProductAttributeValue>? Values { get; set; }
    }
}
