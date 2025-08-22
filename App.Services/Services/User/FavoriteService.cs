using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Infrastructure.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class FavoriteService : IFavoriteService
    {
        private readonly ILogger<FavoriteService> _logger;
        private readonly IGenericRepository<Favorite> _favoriteRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserService userService;

        public FavoriteService(
            IGenericRepository<Favorite> favoriteRepository,
            ILogger<FavoriteService> logger,
            IUnitOfWork unitOfWork,
            UserManager<AppUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            UserService userService)
        {
            _favoriteRepository = favoriteRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            this.userService = userService;
        }

        //Sisteme giriþ yapmýþ kullanýcýlarýn favorilerini getirir.
        public async Task<IEnumerable<Favorite>> GetAllFavoritesAsync()
        {
            var user = await userService.GetCurrentUserAsync();

            if (user == null)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            var existingFavoriteQuery = await _favoriteRepository.GetQueryable();

            var favorites = await existingFavoriteQuery
                .Where(f => f.UserId == user.Id)
                .Include(f => f.Product)
                .ToListAsync();

            return favorites;
        }


        //Sisteme giriþ yapmýþ kullanýcýlarýn favorilerini getirir.
        public async Task<IEnumerable<Favorite>> GetAllFavoritesForAdminAsync()
        {
            var existingFavoriteQuery = await _favoriteRepository.GetQueryable();

            var favorites = await existingFavoriteQuery
                .Include(f => f.User)
                .Include(f => f.Product)
                .ToListAsync();

            return favorites;
        }




        public async Task<Favorite?> GetFavoriteByIdAsync(int id)
        {
            return await _favoriteRepository.GetByIdAsync(id);
        }


        //Kullanýcý sisteme giriþ yapmýþsa, favori ekleyebilir ve productId ile favori ekler.
        public async Task<bool> AddFavoriteAsync(int productId, int? optionId)
        {
            var user = await userService.GetCurrentUserAsync();

            if (user == null)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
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
                    CreatedAt = DateTime.UtcNow,
                    ProductAttributeOptionId = optionId,
                };

                _favoriteRepository.Add(favorite);

                await _unitOfWork.SaveChangesAsync();

                return true;
            }

            return false;
        }


        //Favoriyi Update etmek!
        public async Task UpdateFavoriteAsync(Favorite favorite)
        {
            _favoriteRepository.Update(favorite);
            await _unitOfWork.SaveChangesAsync();
        }



        //Kullanýcý sisteme giriþ yapmýþsa, favori silebilir ve productId ile favori siler.
        public async Task<bool> DeleteFavoriteAsync(int productId)
        {
            var user = await userService.GetCurrentUserAsync();
            if (user == null) throw new UnauthorizedAccessException("User is not authenticated.");

            // GetQueryable() zaten IQueryable döndürüyorsa await gereksiz
            var existingFavorite = await (await _favoriteRepository.GetQueryable())
                .FirstOrDefaultAsync(f => f.ProductId == productId && f.UserId == user.Id);

            if (existingFavorite == null)
                return false; // Kayýt yok, hata çýkmaz

            // EF Core tracking ile Remove
            _favoriteRepository.Delete(existingFavorite.Id);

            try
            {
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Baþka iþlem tarafýndan silinmiþ veya güncellenmiþ olabilir
                return false;
            }
        }


        //Sisteme giriþ yapmýþ kullanýcýnýn kaç tane favorisinde ürün var onu döndürür!
        public async Task<int> GetCountByUserAsync()
        {
            var user = await userService.GetCurrentUserAsync();            

            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found!");
            }

            var favoritedRepositoryQuery = await _favoriteRepository.GetQueryable();

            var favoriteCount = favoritedRepositoryQuery
                .Include(f => f.User)
                .Where(f => f.User!.Id == user.Id).Count();

            return favoriteCount;
        }


        //Favori kýsmýný queryable olarak ele alýyoruz!
        public async Task<IQueryable<Favorite>> GetFavoritesQueryableAsync()
        {
            return await _favoriteRepository.GetQueryable();
        }
    }
}
