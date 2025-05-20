using App.Core.Entities.UserManagment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface IFavoriteService
    {
        Task<IEnumerable<Favorite>> GetAllFavoritesAsync();
        Task<Favorite?> GetFavoriteByIdAsync(int id);
        Task AddFavoriteAsync(Favorite favorite);
        Task UpdateFavoriteAsync(Favorite favorite);
        Task DeleteFavoriteAsync(int id);
    }
}
