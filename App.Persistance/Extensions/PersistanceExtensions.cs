using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Infrastructure.Caching;
using App.Persistance.BackgroundServices;
using App.Persistance.DbContext;
using App.Persistance.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace App.Persistance.Extensions
{
    public static class PersistanceExtensions
    {
        public static void AddDbContexts(this WebApplicationBuilder builder, IConfiguration configuration)
        {
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                //var connectionString = configuration.GetSection(ConnectionStrings.Key).Get<ConnectionStrings>();

                //SqlServer sunucusuna bağlanmaktadır!
                
                //string connectionString = "server=78.142.210.82\\MSSQLSERVER2022;database=EcommerceDataBase;user=morlidoecom;password=61884063Aa*;TrustServerCertificate=True";
                
                string connectionString = "Data Source=DESKTOP-5ESD6TM\\SQLEXPRESS;Initial Catalog=EcommerceDataBase;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
                
                options.UseSqlServer(connectionString, sqlServerOptionsAction =>
                {
                    sqlServerOptionsAction.MigrationsAssembly("App.Persistance");
                });
            });
        }

        public static void AddIdentityServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddIdentity<AppUser, AppRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.Configure<IdentityOptions>(options =>
            {
                /*                
                    DefaultLockoutTimeSpan	5 başarısız girişten sonra 5 dakika kilitle
                    MaxFailedAccessAttempts	Maksimum 5 deneme hakkı
                    AllowedForNewUsers	Yeni kullanıcılara da kilitlenme kuralı uygula                
                 */

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;
                options.SignIn.RequireConfirmedEmail = false;
            });

        }

        public static void AddInfrastructureServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddMemoryCache();

            builder.Services.AddScoped<ICacheService, MemoryCacheService>();

            builder.Services.AddHttpContextAccessor();
        }

        public static void AddPersistanceDIContainer(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            builder.Services.AddScoped<OrderMail>();
            builder.Services.AddScoped<OrderMailJob>();

            builder.Services.AddScoped<TempPaymentSessionCleanupJob>();
            builder.Services.AddScoped<LogCleanupJob>();
        }
    }
}