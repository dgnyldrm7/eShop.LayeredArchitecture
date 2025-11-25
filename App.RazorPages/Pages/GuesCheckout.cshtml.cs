using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    public class GuesCheckoutModel : PageModel
    {
        public async Task<IActionResult> OnGet()
        {
            // Kullanýcý giriþ yapmýþ mý?
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                // Giriþ yapmýþ kullanýcýyý buraya alma
                return RedirectToPage("/Card"); // sepet sayfan hangisiyse
            }

            return Page();
        }

    }
}
