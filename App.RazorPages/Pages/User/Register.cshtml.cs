using App.Core.DTOs.User;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.User
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthService _authService;

        public RegisterModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public RegisterDto RegisterData { get; set; } = new();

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
                var result = await _authService.RegisterAsync(RegisterData);
                  if (result.isSuccess)
                {
                    SuccessMessage = "Hesabınız başarıyla oluşturuldu! Giriş yapabilirsiniz.";
                    // Form verilerini temizle
                    RegisterData = new();
                    return Page();
                }
                else
                {
                    ErrorMessage = result.Message ?? "Kayıt işlemi başarısız.";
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
