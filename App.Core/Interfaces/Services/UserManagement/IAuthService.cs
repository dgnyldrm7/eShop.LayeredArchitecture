using App.Core.DTOs.User;
using App.Core.Result;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.UserManagement;

public interface IAuthService
{
    Task<ServiceResult> LoginAsync(LoginDto loginDto);
    Task<ServiceResult> RegisterAsync(RegisterDto registerDto);
    Task Logout(object response); // Geçici olarak object, UI katmanında HttpResponse ile uyumlandırılacak
    Task<ServiceResult> ChangePasswordAsync(string userEmail, string currentPassword, string newPassword);
    Task<ServiceResult> ConfirmEmailAsync(string userId, string token);
    Task<ServiceResult> SendEmailConfirmationAsync(string userEmail, Func<string, string, string> confirmationLinkBuilder);
    Task<ServiceResult> SendPasswordResetEmailAsync(string userEmail, Func<string, string, string> resetLinkBuilder);
    Task<ServiceResult> ResetPasswordAsync(string userId, string token, string newPassword);
    Task<ServiceResult<UserProfileDto>> GetUserProfileAsync(string userEmail);
    Task<ServiceResult> UpdateUserProfileAsync(string userEmail, UserProfileDto profileDto);
}