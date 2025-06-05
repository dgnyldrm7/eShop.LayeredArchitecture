using App.Core.Entities.ContentManagement;
using App.Core.Interfaces.Repositories;
using App.Core.Interfaces.Services;
using App.Core.Interfaces.UnitOfWork;

namespace App.Services.Services
{
    public class CampaignBannerService : ICampaignBannerService
    {
        private readonly ICampaignBannerRepository _campaignBannerRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CampaignBannerService(ICampaignBannerRepository campaignBannerRepository, IUnitOfWork unitOfWork)
        {
            _campaignBannerRepository = campaignBannerRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CampaignBanner>> GetAllCampaignBannersAsync()
        {
            return await _campaignBannerRepository.GetAllAsync();
        }

        public async Task<IEnumerable<CampaignBanner>> GetActiveCampaignBannersAsync()
        {
            return await _campaignBannerRepository.GetActiveAsync();
        }

        public async Task<CampaignBanner?> GetCampaignBannerByIdAsync(int id)
        {
            return await _campaignBannerRepository.GetByIdAsync(id);
        }        public async Task<CampaignBanner> CreateCampaignBannerAsync(CampaignBanner campaignBanner)
        {
            // Set display order to be the next available order
            var maxOrder = await _campaignBannerRepository.GetMaxDisplayOrderAsync();
            campaignBanner.DisplayOrder = maxOrder + 1;

            await _campaignBannerRepository.AddAsync(campaignBanner);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
            return campaignBanner;
        }

        public async Task UpdateCampaignBannerAsync(CampaignBanner campaignBanner)
        {
            var existingBanner = await _campaignBannerRepository.GetByIdAsync(campaignBanner.Id);
            if (existingBanner == null)
            {
                throw new ArgumentException($"CampaignBanner with id {campaignBanner.Id} not found.");
            }

            // Update all properties
            existingBanner.Title = campaignBanner.Title;
            existingBanner.Subtitle = campaignBanner.Subtitle;
            existingBanner.DiscountText = campaignBanner.DiscountText;
            existingBanner.EndDate = campaignBanner.EndDate;
            existingBanner.ImageUrl = campaignBanner.ImageUrl;
            existingBanner.ButtonText = campaignBanner.ButtonText;
            existingBanner.ButtonLink = campaignBanner.ButtonLink;
            existingBanner.TextColor = campaignBanner.TextColor;
            existingBanner.BackgroundColor = campaignBanner.BackgroundColor;
            existingBanner.DisplayOrder = campaignBanner.DisplayOrder;
            existingBanner.IsActive = campaignBanner.IsActive;

            await _campaignBannerRepository.UpdateAsync(existingBanner);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }        public async Task DeleteCampaignBannerAsync(int id)
        {
            var campaignBanner = await _campaignBannerRepository.GetByIdAsync(id);
            if (campaignBanner != null)
            {
                await _campaignBannerRepository.DeleteAsync(campaignBanner);
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);
            }
        }

        public async Task<bool> CampaignBannerExistsAsync(int id)
        {
            return await _campaignBannerRepository.ExistsAsync(id);
        }
    }
}
