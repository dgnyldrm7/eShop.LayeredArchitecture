using App.Persistance.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace App.Persistance.BackgroundServices
{
    public class PingService : BackgroundService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IServiceProvider _serviceProvider;

        public PingService(IHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
        {
            _httpClientFactory = httpClientFactory;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var client = _httpClientFactory.CreateClient();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var response = await client.GetAsync("https://morlido.com/", stoppingToken);
                    Console.WriteLine($"Ping atıldı: {DateTime.Now}, Status: {response.StatusCode}");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        var firstProduct = await dbContext.products.AsNoTracking().FirstOrDefaultAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ping/Warm-up hatası: {ex.Message}");
                }

                // 4 dakika bekle
                await Task.Delay(TimeSpan.FromMinutes(4), stoppingToken);
            }
        }
    }
}
