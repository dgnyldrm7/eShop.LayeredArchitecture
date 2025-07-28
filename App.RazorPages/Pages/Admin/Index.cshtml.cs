using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin
{
    [Authorize(AuthenticationSchemes = "AdminScheme")]
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
