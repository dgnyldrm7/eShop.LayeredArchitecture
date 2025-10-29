namespace App.RazorPages.Viewmodels
{
    /// <summary>
    /// ViewModel for timed campaign banner with countdown functionality
    /// </summary>
    public class TimedCampaignBannerViewModel
    {
        public List<CampaignBanner> Banners { get; set; } = new List<CampaignBanner>();
        public int AutoSlideInterval { get; set; } = 8000; // 8 seconds
    }

    /// <summary>
    /// Individual campaign banner with countdown timer for limited-time offers
    /// </summary>
    public class CampaignBanner
    {
        /// <summary>
        /// Unique identifier for the campaign
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Large headline text with elegant font (e.g., "Summer 2024")
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Smaller descriptive text (e.g., "Discount up to 50%")
        /// </summary>
        public string Subtitle { get; set; } = string.Empty;

        /// <summary>
        /// Prominent discount text (e.g., "SALE 50%")
        /// </summary>
        public string DiscountText { get; set; } = string.Empty;

        /// <summary>
        /// End date for countdown timer (days, hours, minutes, seconds left)
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Left-side or full-width image URL (e.g., fashion, decor, etc.)
        /// </summary>
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Call-to-action button text (e.g., "SHOP NOW")
        /// </summary>
        public string ButtonText { get; set; } = "SHOP NOW";

        /// <summary>
        /// Destination URL for CTA button
        /// </summary>
        public string ButtonLink { get; set; } = "#";

        /// <summary>
        /// Text color (usually black or white)
        /// </summary>
        public string TextColor { get; set; } = "#333333";

        /// <summary>
        /// Background color to control background tone
        /// </summary>
        public string BackgroundColor { get; set; } = "#ffffff";

        /// <summary>
        /// Whether the campaign is currently active
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Calculated property: Time remaining until end date
        /// </summary>
        public TimeSpan TimeRemaining
        {
            get
            {
                var remaining = EndDate - DateTime.Now;
                return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
            }
        }

        /// <summary>
        /// Calculated property: Whether the campaign has expired
        /// </summary>
        public bool IsExpired => DateTime.Now >= EndDate;

        /// <summary>
        /// Days remaining for countdown display
        /// </summary>
        public int DaysRemaining => Math.Max(0, (int)TimeRemaining.TotalDays);

        /// <summary>
        /// Hours remaining for countdown display
        /// </summary>
        public int HoursRemaining => TimeRemaining.Hours;

        /// <summary>
        /// Minutes remaining for countdown display
        /// </summary>
        public int MinutesRemaining => TimeRemaining.Minutes;

        /// <summary>
        /// Seconds remaining for countdown display
        /// </summary>
        public int SecondsRemaining => TimeRemaining.Seconds;
    }
}
