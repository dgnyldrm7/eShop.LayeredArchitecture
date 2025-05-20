using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.UI.Pages.Users
{
    public class IndexModel : PageModel
    {
        private readonly IAppUserService _appUserService;
        public List<AppUser> Users { get; set; } = new();

        public IndexModel(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public async Task OnGetAsync()
        {
            var result = await _appUserService.GetAllAppUsersAsync();
            Users = result.ToList();
        }
    }
}
