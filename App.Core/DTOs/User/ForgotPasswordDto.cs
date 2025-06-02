using System.ComponentModel.DataAnnotations;

namespace App.Core.DTOs.User;

public class ForgotPasswordDto
{
    [Required(ErrorMessage = "Email adresi gereklidir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir email adresi girin.")]
    public string Email { get; set; } = string.Empty;
}
