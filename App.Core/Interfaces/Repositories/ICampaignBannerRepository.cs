using App.Core.Entities.ContentManagement;
using App.Core.Interfaces;

namespace App.Core.Interfaces.Repositories
{
    public interface ICampaignBannerRepository : IGenericRepository<CampaignBanner>
    {
        Task<IEnumerable<CampaignBanner>> GetActiveAsync();
        Task<bool> ExistsAsync(int id);
        Task<int> GetMaxDisplayOrderAsync();
    }
}
