using App.Core.Common.Entities;

namespace App.Core.Entities.ProductManagment
{
    public class Category : EntityBase<int>
    {
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public string? ImageUrl { get; set; }
        public string? ShopUrl { get; set; }
        public string? AosDelay { get; set; }
        public bool IsPopular { get; set; } = false;
        public List<Product>? Products { get; set; }
    }
}