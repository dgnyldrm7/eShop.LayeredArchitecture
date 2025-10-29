using App.Core.Interfaces.Services.Email;
using App.Core.Settings;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace App.Services.Services
{
    public class OrderMail : IEmailService
    {
        private readonly SmtpSettings _smtpSettings;
        public OrderMail(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings.Value;
        }


        public async Task<bool> SendOrderInfoEmailAsync(string toEmail, string userFullName, string orderNumber, DateTime orderDate, decimal totalAmount, string orderDetailsHtml)
        {
            var subject = "Siparişin Bize Ulaştı! - Morlido E-Ticaret";

            var orderYear = DateTime.Now.Year;

            var body = $@"
                <html>
                <head>
                    <meta charset='UTF-8'>
                    <style>
                        body {{
                            font-family: 'Segoe UI', Tahoma, sans-serif;
                            background-color: #1b1b1b;
                            color: #f0f0f0;
                            margin: 0;
                            padding: 0;
                        }}
                        .email-wrapper {{
                            width: 100%;
                            padding: 20px 0;
                        }}
                        .email-content {{
                            max-width: 700px;
                            margin: auto;
                            background-color: #2c2c2c;
                            border-radius: 8px;
                            overflow: hidden;
                        }}
                        .email-header {{
                            text-align: center;
                            padding: 30px 20px;
                            background-color: #000;
                        }}
                        .email-header img {{
                            max-height: 60px;
                            margin-bottom: 10px;
                        }}
                        .email-header h1 {{
                            color: #f0c75e;
                            font-size: 26px;
                            margin: 0;
                        }}
                        .email-body {{
                            padding: 30px;
                        }}
                        .email-body h2 {{
                            color: #f0c75e;
                            border-bottom: 1px solid #444;
                            padding-bottom: 10px;
                        }}
                        .order-info {{
                            width: 100%;
                            margin-top: 20px;
                            border-collapse: collapse;
                        }}
                        .order-info th, .order-info td {{
                            text-align: left;
                            padding: 10px;
                            border: 1px solid #444;
                            color: #ddd;
                        }}
                        .product-card {{
                            display: flex;
                            background-color: #3a3a3a;
                            border-radius: 6px;
                            margin-top: 20px;
                            overflow: hidden;
                        }}
                        .product-card img {{
                            width: 100px;
                            height: 100px;
                            object-fit: cover;
                            border-right: 1px solid #555;
                        }}
                        .product-info {{
                            padding: 10px 15px;
                        }}
                        .product-info p {{
                            margin: 4px 0;
                            font-size: 14px;
                        }}
                        .email-footer {{
                            text-align: center;
                            font-size: 12px;
                            color: #aaa;
                            padding: 20px;
                            background-color: #111;
                        }}
                        .social-icons img {{
                            width: 24px;
                            margin: 0 6px;
                            vertical-align: middle;
                            filter: grayscale(100%) brightness(200%);
                        }}
                        a {{
                            color: #f0c75e;
                            text-decoration: underline;
                        }}
                    </style>
                </head>
                <body>
                    <div class='email-wrapper'>
                        <div class='email-content'>
                            <div class='email-header'>
                                <img src='https://morlido.com/siteimage/morlido-logotype-gold@4x.png' alt='Morlido Logo' />
                                <h1>Siparişiniz Alındı</h1>
                                <p style='color: #f0c75e'>Teşekkür ederiz, {userFullName}!</p>
                            </div>
                            <div class='email-body'>
                                <h2>Sipariş Bilgileri</h2>
                                <table class='order-info'>
                                    <tr><th>Sipariş Numarası</th><td>{orderNumber}</td></tr>
                                    <tr><th>Sipariş Tarihi</th><td>{orderDate:dd.MM.yyyy HH:mm}</td></tr>
                                    <tr><th>Toplam Tutar</th><td>{totalAmount:C2}</td></tr>
                                </table>

                                <h2>Sipariş Detayları</h2>
                                {orderDetailsHtml}
                                <p style='margin-top: 30px; color: #f0c75e;'>Herhangi bir sorunuz varsa <a href='mailto:destek@morlido.com'>destek@morlido.com</a> adresinden bize ulaşabilirsiniz.</p>

                                <div class='social-icons' style='margin-top: 20px; text-align: center;'>
                                    <a href='https://facebook.com/morlidohome'><img src='https://cdn-icons-png.flaticon.com/512/733/733547.png' alt='Facebook'></a>
                                    <a href='https://twitter.com/morlidohome'><img src='https://cdn-icons-png.flaticon.com/512/733/733579.png' alt='Twitter'></a>
                                    <a href='https://instagram.com/morlidohome'><img src='https://cdn-icons-png.flaticon.com/512/2111/2111463.png' alt='Instagram'></a>
                                </div>
                            </div>
                            <div class='email-footer'>
                                Bu e-posta, Morlido E-Ticaret sistemi tarafından bilgilendirme amaçlı gönderilmiştir.<br />
                                 <p style='color: #ffffff;'> &copy; {orderYear} Morlido | Tüm Hakları Saklıdır. </p>
                            </div>
                        </div>
                    </div>
                </body>
                </html>";

            return await SendEmailAsync(toEmail, subject, body, true);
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

        public Task<bool> SendEmailConfirmationAsync(string toEmail, string confirmationLink)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendPasswordResetEmailAsync(string toEmail, string resetLink)
        {
            throw new NotImplementedException();
        }
    }
}
