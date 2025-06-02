using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace App.Services.Services.User
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ILogger<FavoriteService> _logger;
        private readonly IGenericRepository<Favorite> _favoriteRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;

        public FavoriteService(
            IGenericRepository<Favorite> favoriteRepository,
            ILogger<FavoriteService> logger,
            IUnitOfWork unitOfWork,
            UserManager<AppUser> userManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _favoriteRepository = favoriteRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        //Sisteme giriþ yapmýþ kullanýcýlarýn favorilerini getirir.
        public async Task<IEnumerable<Favorite>> GetAllFavoritesAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                throw new InvalidOperationException("User must be logged in to get favorites.");
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            var existingFavoriteQuery = await _favoriteRepository.GetQueryable();

            var favorites = await existingFavoriteQuery
                .Where(f => f.UserId == user.Id)
                .Include(f => f.Product)
                .ToListAsync();

            return favorites;
        }



        public async Task<Favorite?> GetFavoriteByIdAsync(int id)
        {
            return await _favoriteRepository.GetByIdAsync(id);
        }


        //Kullanýcý sisteme giriþ yapmýþsa, favori ekleyebilir ve productId ile favori ekler.
        public async Task<bool> AddFavoriteAsync(int productId)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                throw new InvalidOperationException("User must be logged in to add a favorite.");
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            var existingFavoriteQuery = await _favoriteRepository.GetQueryable();

            var existingFavorite = await existingFavoriteQuery
                .FirstOrDefaultAsync(f => f.ProductId == productId && f.UserId == user.Id);

            if (existingFavorite == null)
            {
                var favorite = new Favorite
                {
                    ProductId = productId,
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow
                };

                _favoriteRepository.Add(favorite);

                await _unitOfWork.SaveChangesAsync(CancellationToken.None);

                return true;
            }

            return false;
        }



        public async Task UpdateFavoriteAsync(Favorite favorite)
        {
            _favoriteRepository.Update(favorite);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }



        //Kullanýcý sisteme giriþ yapmýþsa, favori silebilir ve productId ile favori siler.
        public async Task<bool> DeleteFavoriteAsync(int productId)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                throw new InvalidOperationException("User must be logged in to add a favorite.");
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                throw new InvalidOperationException("User not found.");
            }

            var existingFavoriteQuery = await _favoriteRepository.GetQueryable();

            var existingFavorite = await existingFavoriteQuery
                .FirstOrDefaultAsync(f => f.ProductId == productId && f.UserId == user.Id);

            if (existingFavorite != null)
            {
                _favoriteRepository.Delete(existingFavorite.Id);

                await _unitOfWork.SaveChangesAsync(CancellationToken.None);

                return true;
            }

            return false;
        }
    }
}
