namespace App.Core.DTOs.Order
{
    public class OrderSummaryDto
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }

        // UI için gereken alanlar
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string FirstPhotoUrl { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal RegularPrice { get; set; }
        public decimal DiscountPrice { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;


        public string? AttributeOptionValue { get; set; }

        // Opsiyonel seçilen beden vs.
        public List<AttributeSummaryDto> Attributes { get; set; } = new();

    }


    public class AttributeSummaryDto
    {
        public string AttributeName { get; set; } = string.Empty;
        public string OptionValue { get; set; } = string.Empty;
    }
}
