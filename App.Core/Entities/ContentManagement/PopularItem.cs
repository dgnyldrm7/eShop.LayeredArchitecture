using App.Core.Common.Entities;

namespace App.Core.Entities.ContentManagement
{
    public class PopularItem : EntityBase<int>
    {
        public string Name { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string ShopUrl { get; set; } = string.Empty;
        public string AosDelay { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 1;
    }
}
