using App.Core.Entities.UserManagment;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace App.Infrastructure.User
{
    public class UserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(UserManager<AppUser> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Sisteme giriş yapmış olan kullanıcının bilgilerini alır.AppUser tipinde bir nesne döner. Eğer kullanıcı giriş yapmamışsa null döner.
        /// </summary>
        /// <returns></returns>
        public async Task<AppUser?> GetCurrentUserAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            return user;
        }


        /// <summary>
        /// Sisteme giriş yapmış olan kullanıcının ID'sini alır. Eğer kullanıcı giriş yapmamışsa UnauthorizedAccessException fırlatır.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="UnauthorizedAccessException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<string> GetCurrentUserIdAsync()
        {
            var user = await GetCurrentUserAsync();

            if (user == null)
            {
                throw new UnauthorizedAccessException("User is not authenticated.");
            }

            var userId = user.Id;

            if (string.IsNullOrEmpty(userId))
            {
                throw new InvalidOperationException("User ID is null or empty.");
            }

            return userId;
        }
    }
}
