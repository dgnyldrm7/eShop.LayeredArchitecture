using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class AppRoleService : IAppRoleService
    {
        private readonly ILogger<AppRoleService> _logger;
        private readonly RoleManager<AppRole> _roleManager;

        public AppRoleService(
            RoleManager<AppRole> roleManager,
            ILogger<AppRoleService> logger)
        {
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task<IEnumerable<AppRole>> GetAllAppRolesAsync()
        {
            return await Task.FromResult(_roleManager.Roles.ToList());
        }

        public async Task<AppRole?> GetAppRoleByIdAsync(string id)
        {
            return await _roleManager.FindByIdAsync(id);
        }

        public async Task<ServiceResult> AddAppRoleAsync(AppRole appRole)
        {
            var result = await _roleManager.CreateAsync(appRole);
            if (!result.Succeeded)
            {
                var errorMsg = string.Join("; ", result.Errors.Select(e => e.Description));
                _logger.LogError("AppRole eklenemedi: {Error}", errorMsg);
                return ServiceResult.FailResult(errorMsg);
            }
            return ServiceResult.SuccessResult("Rol başarıyla eklendi.", appRole);
        }

        public async Task<ServiceResult> UpdateAppRoleAsync(AppRole appRole)
        {
            var result = await _roleManager.UpdateAsync(appRole);
            if (!result.Succeeded)
            {
                var errorMsg = string.Join("; ", result.Errors.Select(e => e.Description));
                _logger.LogError("AppRole güncellenemedi: {Error}", errorMsg);
                return ServiceResult.FailResult(errorMsg);
            }
            return ServiceResult.SuccessResult("Rol başarıyla güncellendi.", appRole);
        }

        public async Task<ServiceResult> DeleteAppRoleAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                _logger.LogWarning("Rol bulunamadı: {RoleId}", id);
                return ServiceResult.FailResult("Rol bulunamadı.");
            }
            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
            {
                var errorMsg = string.Join("; ", result.Errors.Select(e => e.Description));
                _logger.LogError("AppRole silinemedi: {Error}", errorMsg);
                return ServiceResult.FailResult(errorMsg);
            }
            return ServiceResult.SuccessResult("Rol başarıyla silindi.");
        }
    }
}
