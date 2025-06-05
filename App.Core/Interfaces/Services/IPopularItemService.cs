using App.Core.Entities.ContentManagement;
using App.Core.Result;

namespace App.Core.Interfaces.Services
{
    public interface IPopularItemService
    {
        Task<ServiceResult<List<PopularItem>>> GetActivePopularItemsAsync();
        Task<ServiceResult<List<PopularItem>>> GetAllPopularItemsAsync();
        Task<ServiceResult<PopularItem>> GetPopularItemByIdAsync(int id);
        Task<ServiceResult<PopularItem>> CreatePopularItemAsync(PopularItem popularItem);
        Task<ServiceResult<PopularItem>> UpdatePopularItemAsync(PopularItem popularItem);
        Task<ServiceResult<bool>> DeletePopularItemAsync(int id);
        Task<ServiceResult<bool>> TogglePopularItemStatusAsync(int id);
    }
}
