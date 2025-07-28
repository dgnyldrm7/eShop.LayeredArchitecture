using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace App.RazorPages.Pages.Admin
{
    public class LoginModel : PageModel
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
            if (Email == "admin@example.com" && Password == "123456")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Email),
                    new Claim(ClaimTypes.Role, "User")
                };

                var claimsIdentity = new ClaimsIdentity(claims, "UserScheme");

                await HttpContext.SignInAsync("UserScheme", new ClaimsPrincipal(claimsIdentity));

                return RedirectToPage("/Admin/User/Login");
            }

            ErrorMessage = "E-posta veya þifre hatalý.";
            return Page();
        }
    }
}
