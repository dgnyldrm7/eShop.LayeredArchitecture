using App.Core.DTOs;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.UI.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthService _authService;
        public RegisterModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public RegisterDto Input { get; set; } = new();
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _authService.Register(Input);
            if (!result.isSuccess)
            {
                ErrorMessage = result.Message;
                return Page();
            }
            SuccessMessage = "Kayıt başarılı! Giriş yapabilirsiniz.";
            return RedirectToPage("/Login");
        }
    }
}
