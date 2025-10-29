using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace App.RazorPages.Pages.Admin.Shared
{
    public class AuthLoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            // proccess
        }

        public async Task<IActionResult> OnPostAsync()
        {
            //Denemelik-test bilgi!
            if (Email == "emsabilisimteknoloji@gmail.com" && Password == "Salmantek1.*")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Email),
                    new Claim(ClaimTypes.Role, "Admin")
                };

                var claimsIdentity = new ClaimsIdentity(claims, "AdminScheme");

                await HttpContext.SignInAsync("AdminScheme", new ClaimsPrincipal(claimsIdentity));

                return RedirectToPage("/Admin/Index");
            }

            ErrorMessage = "E-posta veya þifre hatalý.";
            return Page();
        }

    }
}
