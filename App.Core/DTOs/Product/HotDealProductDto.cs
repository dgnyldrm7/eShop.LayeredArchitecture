namespace App.Core.DTOs.Product;

public class HotDealProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string FirstPhotoUrl { get; set; } = string.Empty;
    public decimal RegularPrice { get; set; }
    public decimal DiscountPrice { get; set; }
    
    public int Stock { get; set; }
    public bool IsActive { get; set; }
    public int AverageRating { get; set; }
    public int RatingCount { get; set; }
    public DateTime CreatedDate { get; set; }
} 