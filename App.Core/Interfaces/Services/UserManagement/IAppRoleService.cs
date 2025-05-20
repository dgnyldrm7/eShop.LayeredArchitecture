using App.Core.Entities.UserManagment;
using App.Core.Result;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.UserManagement
{
    public interface IAppRoleService
    {
        Task<IEnumerable<AppRole>> GetAllAppRolesAsync();
        Task<AppRole?> GetAppRoleByIdAsync(string id);
        Task<ServiceResult> AddAppRoleAsync(AppRole appRole);
        Task<ServiceResult> UpdateAppRoleAsync(AppRole appRole);
        Task<ServiceResult> DeleteAppRoleAsync(string id);
    }
}
