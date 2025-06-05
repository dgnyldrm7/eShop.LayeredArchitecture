using App.Infrastructure.Iyzico;
using App.Persistance.Extensions;
using App.Persistance.Options;
using App.Services.Extensions;
using FluentValidation.AspNetCore;
using Iyzipay;
using App.Persistance.DbContext;
using App.Persistance.SeedData.ContentSeed;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// FluentValidation Configuration (Updated to new recommended approach)
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

//Persistance -> AddDbContext and Identity DbContext
//For IOptions<ConnectionStrings> - bind etme i�lemi
builder.Services.Configure<ConnectionStrings>(builder.Configuration.GetSection(ConnectionStrings.Key));

builder.AddDbContexts(builder.Configuration);

builder.AddIdentityServices();

builder.AddInfrastructureServices();

builder.AddPersistanceDIContainer();

builder.AddServiceDIContainer();

//Iyzico Configuration
builder.Services.AddSingleton(new Options
{
    ApiKey = "sandbox-nrVdXISX9rIxw1r2HqUwy5YWNapjFhJ3",
    SecretKey = "sandbox-R69TnyCBCuyc4A94GGTcI2y5oVmrirVS",
    BaseUrl = "https://sandbox-api.iyzipay.com"
});
builder.Services.AddScoped<IyzicoService>();


//BURDA COOKIE ��LEMLER�NE GER� D�N!!!

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "Morlidocom";

    options.LoginPath = "/User/Login";
    options.LogoutPath = "/User/Logout";
    options.AccessDeniedPath = "/User/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
});

builder.Services.AddHttpContextAccessor();

builder.Logging.ClearProviders(); // �nce t�m loggerlar� sil
builder.Logging.AddConsole(); // sonra sadece ihtiyac�n olanlar� ekle (mesela Console)


// 2. Add session-related services
builder.Services.AddDistributedMemoryCache(); // Bellek içi session saklama
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}




app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapRazorPages();

// Seed data'ları çalıştır
/*using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Hero Slider seed data'ları
    if (!context.heroSliders.Any())
    {
        var heroSliders = HeroSliderSeed.GetHeroSliders();
        context.heroSliders.AddRange(heroSliders);
        await context.SaveChangesAsync();
    }
}*/

app.Run();