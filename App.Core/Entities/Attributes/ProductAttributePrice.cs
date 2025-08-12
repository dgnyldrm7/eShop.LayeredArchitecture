using App.Core.Common.Entities;
using App.Core.Entities.ProductManagment;

namespace App.Core.Entities.Attributes
{
    public class ProductAttributePrice : EntityBase<int>
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public int ProductAttributeOptionId { get; set; }
        public ProductAttributeOption ProductAttributeOption { get; set; } = default!;

        public decimal Price { get; set; }
    }
}
