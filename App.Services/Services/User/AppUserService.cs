using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class AppUserService : IAppUserService
    {
        private readonly ILogger<AppUserService> _logger;
        private readonly UserManager<AppUser> _userManager;

        public AppUserService(
            UserManager<AppUser> userManager,
            ILogger<AppUserService> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IEnumerable<AppUser>> GetAllAppUsersAsync()
        {
            return await Task.FromResult(_userManager.Users.ToList());
        }

        public async Task<AppUser?> GetAppUserByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<ServiceResult> AddAppUserAsync(AppUser appUser, string password)
        {
            var result = await _userManager.CreateAsync(appUser, password);

            if (!result.Succeeded)
            {
                var errorMsg = string.Join("; ", result.Errors.Select(e => e.Description));
                _logger.LogError("AppUser eklenemedi: {Error}", errorMsg);
                return ServiceResult.FailResult(errorMsg);
            }
            return ServiceResult.SuccessResult("Kullanıcı başarıyla eklendi.", appUser);
        }

        public async Task<ServiceResult> UpdateAppUserAsync(AppUser appUser)
        {
            var result = await _userManager.UpdateAsync(appUser);
            if (!result.Succeeded)
            {
                var errorMsg = string.Join("; ", result.Errors.Select(e => e.Description));
                _logger.LogError("AppUser güncellenemedi: {Error}", errorMsg);
                return ServiceResult.FailResult(errorMsg);
            }
            return ServiceResult.SuccessResult("Kullanıcı başarıyla güncellendi.", appUser);
        }

        public async Task<ServiceResult> DeleteAppUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("Kullanıcı bulunamadı: {UserId}", id);
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");
            }
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errorMsg = string.Join("; ", result.Errors.Select(e => e.Description));
                _logger.LogError("AppUser silinemedi: {Error}", errorMsg);
                return ServiceResult.FailResult(errorMsg);
            }
            return ServiceResult.SuccessResult("Kullanıcı başarıyla silindi.");
        }
    }
}
