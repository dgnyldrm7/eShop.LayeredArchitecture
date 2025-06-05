using App.Core.Common.Entities;
using App.Core.Entities.ContentManagement;
using App.Core.Interfaces;

namespace App.Core.Interfaces.Repositories
{
    public interface IPopularItemRepository : IGenericRepository<PopularItem>
    {
        Task<List<PopularItem>> GetActivePopularItemsAsync();
        Task<List<PopularItem>> GetPopularItemsByDisplayOrderAsync();
    }
}
