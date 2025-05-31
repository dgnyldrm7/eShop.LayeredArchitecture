using App.Core.DTOs.User;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.User
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService _authService;

        public LoginModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public LoginDto LoginData { get; set; } = new();

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
            // Sayfa yüklendiğinde çalışır
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var result = await _authService.LoginAsync(LoginData);
                  if (result.isSuccess)
                {
                    SuccessMessage = "Giriş başarılı! Yönlendiriliyorsunuz...";
                    // TODO: Cookie/Session işlemleri eklenecek
                    return RedirectToPage("/Index");
                }
                else
                {
                    ErrorMessage = result.Message ?? "Giriş işlemi başarısız.";
                    return Page();
                }
            }            catch (Exception)
            {
                ErrorMessage = "Bir hata oluştu. Lütfen tekrar deneyiniz.";
                return Page();
            }
        }
    }
}
