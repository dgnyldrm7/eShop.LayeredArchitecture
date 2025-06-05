using Microsoft.AspNetCore.Mvc;
using App.RazorPages.Viewmodels;
using App.Core.Interfaces.Services;

namespace App.RazorPages.ViewComponents
{
    public class CampaignBannerViewComponent : ViewComponent
    {
        private readonly ICampaignBannerService _campaignBannerService;

        public CampaignBannerViewComponent(ICampaignBannerService campaignBannerService)
        {
            _campaignBannerService = campaignBannerService;
        }        public async Task<IViewComponentResult> InvokeAsync()
        {
            var campaignBanners = await _campaignBannerService.GetActiveCampaignBannersAsync();
            
            var model = new TimedCampaignBannerViewModel
            {
                Banners = campaignBanners?.Select(cb => new CampaignBanner
                {
                    Id = cb.Id,
                    Title = cb.Title,
                    Subtitle = cb.Subtitle,
                    DiscountText = cb.DiscountText,
                    EndDate = cb.EndDate,
                    ImageUrl = cb.ImageUrl,
                    ButtonText = cb.ButtonText,
                    ButtonLink = cb.ButtonLink,
                    TextColor = cb.TextColor,
                    BackgroundColor = cb.BackgroundColor,
                    IsActive = cb.IsActive
                }).ToList() ?? new List<CampaignBanner>()
            };

            return View(model);
        }
    }
}
