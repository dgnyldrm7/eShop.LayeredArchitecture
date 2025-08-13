namespace App.Core.DTOs.Attributes
{
    public class ProductSizeDto
    {
        public int Id { get; set; }
        public string Value { get; set; } = default!;
        public decimal Price { get; set; } = default!;
    }
}