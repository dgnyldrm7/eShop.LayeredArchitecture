using App.Core.Common.Entities;

namespace App.Core.Entities
{
    public class ExternalConstant : EntityBase<int>
    {
        public string? Location { get; set; }
        public string? ContentText { get; set; }
        public string? Link { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }
}