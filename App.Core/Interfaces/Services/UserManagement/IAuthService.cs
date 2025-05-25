using App.Core.DTOs;
using App.Core.Result;
using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.UserManagement;

public interface IAuthService
{
    Task<ServiceResult> LoginAsync(string userMail, string password);
    Task<ServiceResult> Register(RegisterDto model);
    Task Logout(object response); // Geçici olarak object, UI katmanında HttpResponse ile uyumlandırılacak
    Task<ServiceResult> ChangePasswordAsync(string userEmail, string currentPassword, string newPassword);
    Task<ServiceResult> ConfirmEmailAsync(string userId, string token);
    Task<ServiceResult> SendEmailConfirmationAsync(string userEmail, Func<string, string, string> confirmationLinkBuilder);
    Task<ServiceResult> SendPasswordResetEmailAsync(string userEmail, Func<string, string, string> resetLinkBuilder);
    Task<ServiceResult> ResetPasswordAsync(string userId, string token, string newPassword);
}