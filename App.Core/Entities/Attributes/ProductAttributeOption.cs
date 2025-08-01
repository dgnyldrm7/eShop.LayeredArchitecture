using App.Core.Common.Entities;

namespace App.Core.Entities.Attributes
{
    public class ProductAttributeOption : EntityBase<int>
    {
        public int ProductAttributeId { get; set; }
        public string Value { get; set; } = default!;
        public ProductAttribute? ProductAttribute { get; set; }
    }
}