namespace App.Core.DTOs.Attributes
{
    public class ProductAttributeDto
    {
        public List<ProductSizePriceDto> SizePrice { get; set; } = new();

    }



    public class ProductSizePriceDto
    {
        public string SizeOptionsRaw { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public IEnumerable<string> SizeOptions =>
            SizeOptionsRaw?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim()) ?? new List<string>();
    }
}