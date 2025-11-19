using App.Core.DTOs.Attributes;

namespace App.Core.DTOs.Product
{
    public class UpdateAllProductFeatureDto
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? BrandName { get; set; }
        public decimal RegularPrice { get; set; }
        public decimal DiscountPrice { get; set; }
        public int Stock { get; set; }
        public bool IsShippingFree { get; set; }

        public List<AttributePriceDto>? AttributePrices { get; set; }
        public List<NewVariantDto>? NewVariants { get; set; }
        public List<int>? DeletedVariantOptionIds { get; set; }

    }

}
