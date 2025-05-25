using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ILogger<FavoriteService> _logger;
        private readonly IGenericRepository<Favorite> _favoriteRepository;
        private readonly IUnitOfWork _unitOfWork;

        public FavoriteService(
            IGenericRepository<Favorite> favoriteRepository,
            ILogger<FavoriteService> logger,
            IUnitOfWork unitOfWork)
        {
            _favoriteRepository = favoriteRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Favorite>> GetAllFavoritesAsync()
        {
            return await _favoriteRepository.GetAllAsync();
        }

        public async Task<Favorite?> GetFavoriteByIdAsync(int id)
        {
            return await _favoriteRepository.GetByIdAsync(id);
        }

        public async Task AddFavoriteAsync(Favorite favorite)
        {
            _favoriteRepository.Add(favorite);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateFavoriteAsync(Favorite favorite)
        {
            _favoriteRepository.Update(favorite);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteFavoriteAsync(int id)
        {
            _favoriteRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
