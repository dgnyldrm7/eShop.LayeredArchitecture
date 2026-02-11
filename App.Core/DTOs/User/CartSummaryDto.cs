namespace App.Core.DTOs.User
{
    public class CartSummaryDto
    {
        public int CartId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal CargoFee { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Total { get; set; }
        public bool IsFreeShipping => CargoFee == 0;
        public bool HasCoupon { get; set; }
        public bool IsFirstOrder { get; set; }
        public string? CouponCode { get; set; }

        public List<CartItemSummaryDto> Items { get; set; } = new();
    }

    public class CartItemSummaryDto
    {
        public int CartItemId { get; set; }
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public string Slug { get; set; }
        public string Name { get; set; }
        public string FirstPhotoUrl { get; set; }
        public string CategoryName { get; set; }
        public string? AttributeOptionValue { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }

}
