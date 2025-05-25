using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.UI.Pages
{
    public class FavoritesModel : PageModel
    {
        private readonly IFavoriteService _favoriteService;
        public List<Favorite> Favorites { get; set; } = new();
        public FavoritesModel(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }
        public async Task OnGetAsync()
        {
            // Kullanıcı kimliği örnek: User.Identity.Name veya bir UserId alınmalı
            string userId = "test-user"; // TODO: Gerçek kullanıcıdan alınacak
            Favorites = (await _favoriteService.GetAllFavoritesAsync()).Where(f => f.UserId == userId).ToList();
        }
    }
}
