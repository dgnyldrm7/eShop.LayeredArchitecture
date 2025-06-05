using App.Core.Entities.ContentManagement;
using App.Core.Interfaces.Repositories;
using App.Persistance.DbContext;
using Microsoft.EntityFrameworkCore;

namespace App.Persistance.Repositories
{
    public class CampaignBannerRepository : GenericRepository<CampaignBanner>, ICampaignBannerRepository
    {
        public CampaignBannerRepository(AppDbContext context) : base(context)
        {
        }        public async Task<IEnumerable<CampaignBanner>> GetActiveAsync()
        {
            return await _context.CampaignBanners
                .Where(cb => cb.IsActive && cb.EndDate > DateTime.Now)
                .OrderBy(cb => cb.DisplayOrder)
                .ThenByDescending(cb => cb.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.CampaignBanners.AnyAsync(cb => cb.Id == id);
        }

        public async Task<int> GetMaxDisplayOrderAsync()
        {
            if (!await _context.CampaignBanners.AnyAsync())
                return 0;
                
            return await _context.CampaignBanners.MaxAsync(cb => cb.DisplayOrder);
        }
    }
}
