using App.Core.Entities.UserManagment;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface IFavoriteService
    {
        Task<IEnumerable<Favorite>> GetAllFavoritesAsync();
        Task<IEnumerable<Favorite>> GetAllFavoritesForAdminAsync();
        Task<IQueryable<Favorite>> GetFavoritesQueryableAsync();
        Task<Favorite?> GetFavoriteByIdAsync(int id);
        Task<bool> AddFavoriteAsync(int productId, int? optionId = null);
        Task UpdateFavoriteAsync(Favorite favorite);
        Task<bool> DeleteFavoriteAsync(int productId);
        Task<int> GetCountByUserAsync();
    }
}
