using App.Core.Common.Entities;

namespace App.Core.Entities.ContentManagement
{
    public class CampaignBanner : EntityBase<int>
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string DiscountText { get; set; } = string.Empty;
        public DateTime EndDate { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string ButtonText { get; set; } = "SHOP NOW";
        public string ButtonLink { get; set; } = "#";
        public string TextColor { get; set; } = "#333333";
        public string BackgroundColor { get; set; } = "#ffffff";
        public bool IsActive { get; set; } = true;        public int DisplayOrder { get; set; }
        
        // Computed properties
        public TimeSpan TimeRemaining
        {
            get
            {
                var remaining = EndDate - DateTime.Now;
                return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
            }
        }
        
        public bool IsExpired => DateTime.Now >= EndDate;
        
        public int DaysRemaining => Math.Max(0, (int)TimeRemaining.TotalDays);
        
        public int HoursRemaining => TimeRemaining.Hours;
        
        public int MinutesRemaining => TimeRemaining.Minutes;
        
        public int SecondsRemaining => TimeRemaining.Seconds;
    }
}
