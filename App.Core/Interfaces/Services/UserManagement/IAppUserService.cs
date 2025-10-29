using App.Core.Entities.UserManagment;
using App.Core.Result;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface IAppUserService
    {
        Task<IEnumerable<AppUser>> GetAllAppUsersAsync();
        Task<AppUser?> GetAppUserByIdAsync(string id);
        Task<ServiceResult> AddAppUserAsync(AppUser appUser, string password);
        Task<ServiceResult> UpdateAppUserAsync(AppUser appUser);
        Task<ServiceResult> DeleteAppUserAsync(string id);
    }
}
