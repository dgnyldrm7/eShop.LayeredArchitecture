using App.Core.Entities.ContentManagement;
using App.Core.Interfaces.Repositories;
using App.Persistance.DbContext;
using Microsoft.EntityFrameworkCore;

namespace App.Persistance.Repositories
{
    public class PopularItemRepository : GenericRepository<PopularItem>, IPopularItemRepository
    {
        public PopularItemRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<PopularItem>> GetActivePopularItemsAsync()
        {
            return await _context.PopularItems
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<PopularItem>> GetPopularItemsByDisplayOrderAsync()
        {
            return await _context.PopularItems
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToListAsync();
        }
    }
}
