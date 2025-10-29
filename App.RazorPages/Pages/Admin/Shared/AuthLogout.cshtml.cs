using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin.Shared
{
    public class AuthLogoutModel : PageModel
    {
        public async Task<IActionResult> OnGet()
        {
            await HttpContext.SignOutAsync("AdminScheme");
            return RedirectToPage("/Admin/Shared/AuthLogin");
        }
    }
}
