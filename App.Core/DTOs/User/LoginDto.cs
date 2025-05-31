using System.ComponentModel.DataAnnotations;

namespace App.Core.DTOs.User
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email alanı zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Şifre alanı zorunludur")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
        public string Password { get; set; } = default!;

        public bool RememberMe { get; set; } = false;
    }
}
