using App.Core.Interfaces.Services.Email;
using App.Core.Settings;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace App.Services.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _smtpSettings;

        public EmailService(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings.Value;
        }

        public async Task<bool> SendWelcomeEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                using var smtpClient = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    EnableSsl = _smtpSettings.EnableSsl,
                    Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password)
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.UserName, "Morlido"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };

                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                // Log error - burada loglama servisi kullanılabilir
                Console.WriteLine($"Email gönderme hatası: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendSaleNotificationEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            return true;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                using var smtpClient = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    EnableSsl = _smtpSettings.EnableSsl,
                    Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password)
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.UserName, "Morlido E-Commerce"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };

                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                // Log error - burada loglama servisi kullanılabilir
                Console.WriteLine($"Email gönderme hatası: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetLink)
        {
            var subject = "Şifre Sıfırlama - Morlido E-Commerce";
            var body = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #007bff; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #f9f9f9; }}
                        .button {{ display: inline-block; padding: 12px 24px; background-color: #007bff; color: white; text-decoration: none; border-radius: 4px; margin: 20px 0; }}
                        .footer {{ padding: 20px; text-align: center; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>Şifre Sıfırlama</h1>
                        </div>
                        <div class='content'>
                            <p>Merhaba,</p>
                            <p>Şifrenizi sıfırlamak için bir talepte bulundunuz. Aşağıdaki butona tıklayarak yeni şifrenizi oluşturabilirsiniz:</p>
                            <p style='text-align: center;'>
                                <a href='{resetLink}' class='button'>Şifremi Sıfırla</a>
                            </p>
                            <p>Bu link 24 saat boyunca geçerlidir. Eğer şifre sıfırlama talebinde bulunmadıysanız, bu e-postayı dikkate almayın.</p>
                            <p>Güvenliğiniz için bu linki kimseyle paylaşmayın.</p>
                        </div>
                        <div class='footer'>
                            <p>Bu e-posta Morlido E-Commerce tarafından gönderilmiştir.</p>
                        </div>
                    </div>
                </body>
                </html>";

            return await SendEmailAsync(toEmail, subject, body, true);
        }

        public async Task<bool> SendEmailConfirmationAsync(string toEmail, string confirmationLink)
        {
            var subject = "E-posta Onayı - Morlido E-Commerce";
            var body = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; line-height: 1.6; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #28a745; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; background-color: #f9f9f9; }}
                        .button {{ display: inline-block; padding: 12px 24px; background-color: #28a745; color: white; text-decoration: none; border-radius: 4px; margin: 20px 0; }}
                        .footer {{ padding: 20px; text-align: center; color: #666; font-size: 12px; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>E-posta Onayı</h1>
                        </div>
                        <div class='content'>
                            <p>Merhaba,</p>
                            <p>Morlido E-Commerce'e hoş geldiniz! Hesabınızı aktifleştirmek için e-posta adresinizi onaylamanız gerekmektedir.</p>
                            <p style='text-align: center;'>
                                <a href='{confirmationLink}' class='button'>E-postamı Onayla</a>
                            </p>
                            <p>Bu onay linkini tıkladıktan sonra hesabınız aktif hale gelecek ve alışveriş yapmaya başlayabileceksiniz.</p>
                        </div>
                        <div class='footer'>
                            <p>Bu e-posta Morlido E-Commerce tarafından gönderilmiştir.</p>
                        </div>
                    </div>
                </body>
                </html>";

            return await SendEmailAsync(toEmail, subject, body, true);
        }
    }
}
