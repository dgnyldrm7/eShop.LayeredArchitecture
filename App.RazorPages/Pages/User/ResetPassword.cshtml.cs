using App.Core.DTOs.User;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.User
{
    public class ResetPasswordModel : PageModel
    {
        private readonly IAuthService _authService;

        public ResetPasswordModel(IAuthService authService)
        {
            _authService = authService;
        }        [BindProperty]
        public ResetPasswordDto ResetData { get; set; } = new();

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public IActionResult OnGet(string? userId, string? token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                ErrorMessage = "Geçersiz şifre sıfırlama linki.";
                return Page();
            }

            ResetData.UserId = userId;
            ResetData.Token = token;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (string.IsNullOrEmpty(ResetData.UserId) || string.IsNullOrEmpty(ResetData.Token))
            {
                ErrorMessage = "Geçersiz şifre sıfırlama linki.";
                return Page();
            }

            if (ResetData.NewPassword != ResetData.ConfirmPassword)
            {
                ErrorMessage = "Şifreler eşleşmiyor.";
                return Page();
            }

            var result = await _authService.ResetPasswordAsync(ResetData.UserId, ResetData.Token, ResetData.NewPassword);            if (result.isSuccess)
            {
                SuccessMessage = "Şifreniz başarıyla sıfırlandı. Artık yeni şifrenizle giriş yapabilirsiniz.";
                // Form temizle
                ResetData = new ResetPasswordDto { UserId = ResetData.UserId, Token = ResetData.Token };
            }
            else
            {
                ErrorMessage = result.Message;
            }

            return Page();
        }
    }
}
