using System.Threading.Tasks;

namespace App.Core.Interfaces.Services.Email;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
    Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetLink);
    Task<bool> SendEmailConfirmationAsync(string toEmail, string confirmationLink);
}
