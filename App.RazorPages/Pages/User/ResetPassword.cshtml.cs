using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace App.RazorPages.Pages.User
{
    public class ResetPasswordModel : PageModel
    {
        private readonly IAuthService _authService;

        public ResetPasswordModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public ResetPasswordData ResetData { get; set; } = new();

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

            var result = await _authService.ResetPasswordAsync(ResetData.UserId, ResetData.Token, ResetData.NewPassword);

            if (result.isSuccess)
            {
                SuccessMessage = "Şifreniz başarıyla sıfırlandı. Artık yeni şifrenizle giriş yapabilirsiniz.";
                // Form temizle
                ResetData = new ResetPasswordData { UserId = ResetData.UserId, Token = ResetData.Token };
            }
            else
            {
                ErrorMessage = result.Message;
            }

            return Page();
        }
    }

    public class ResetPasswordData
    {
        public string UserId { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre gereklidir.")]
        [StringLength(100, ErrorMessage = "Şifre en az {2} karakter olmalıdır.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre onayı gereklidir.")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Şifreler eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
