using Microsoft.Extensions.Logging;
namespace App.Persistance.BackgroundServices
{
    public class OrderMailJob
    {
        private readonly OrderMail _orderMail;
        private readonly ILogger<OrderMailJob> _logger;

        public OrderMailJob(OrderMail orderMail, ILogger<OrderMailJob> logger)
        {
            _orderMail = orderMail;
            _logger = logger;
        }


        public async Task SendOrderMailAsync(
        string toEmail,
        string userFullName,
        string orderNumber,
        DateTime orderDate,
        decimal totalAmount,
        string orderDetailsHtml)
        {
            try
            {
                var result = await _orderMail.SendOrderInfoEmailAsync(
                    toEmail,
                    userFullName,
                    orderNumber,
                    orderDate,
                    totalAmount,
                    orderDetailsHtml);

                if (result)
                    _logger.LogInformation("Hangfire mail gönderildi | {Email}", toEmail);
                else
                    _logger.LogWarning("Hangfire mail başarısız | {Email}", toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hangfire mail exception");
                throw; // retry çalışsın
            }
        }
    }
}
