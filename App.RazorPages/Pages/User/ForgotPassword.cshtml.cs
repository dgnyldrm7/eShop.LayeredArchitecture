using App.Core.DTOs.User;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.User
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly IAuthService _authService;

        public ForgotPasswordModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (string.IsNullOrEmpty(Email))
            {
                ErrorMessage = "Email adresi gereklidir.";
                return Page();
            }

            // Reset link builder function
            string ResetLinkBuilder(string userId, string token) =>
                Url.Page("/User/ResetPassword", null, new { userId, token }, Request.Scheme) ?? "";            var result = await _authService.SendPasswordResetEmailAsync(Email, ResetLinkBuilder);

            if (result.isSuccess)
            {
                SuccessMessage = "Şifre sıfırlama linki email adresinize gönderildi.";
                Email = string.Empty; // Form temizle
            }
            else
            {
                ErrorMessage = result.Message;
            }

            return Page();
        }
    }
}
