namespace App.Core.DTOs.Product
{
    public class AllProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int CategoryId { get; set; } 
        public string FirstPhotoUrl { get; set; } = string.Empty;
        public decimal RegularPrice { get; set; }
        public decimal DiscountPrice { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
