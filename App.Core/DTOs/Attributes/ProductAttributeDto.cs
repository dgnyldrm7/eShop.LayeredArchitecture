namespace App.Core.DTOs.Attributes
{
    public class ProductAttributeDto
    {
        public string SizeOptionsRaw { get; set; } = string.Empty;

        public IEnumerable<string> SizeOptions =>
            SizeOptionsRaw?
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim()) ?? new List<string>();
    }
}