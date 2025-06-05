using App.Core.Entities.ContentManagement;

namespace App.Core.Interfaces.Services
{
    public interface ICampaignBannerService
    {
        Task<IEnumerable<CampaignBanner>> GetAllCampaignBannersAsync();
        Task<IEnumerable<CampaignBanner>> GetActiveCampaignBannersAsync();
        Task<CampaignBanner?> GetCampaignBannerByIdAsync(int id);
        Task<CampaignBanner> CreateCampaignBannerAsync(CampaignBanner campaignBanner);
        Task UpdateCampaignBannerAsync(CampaignBanner campaignBanner);
        Task DeleteCampaignBannerAsync(int id);
        Task<bool> CampaignBannerExistsAsync(int id);
    }
}
