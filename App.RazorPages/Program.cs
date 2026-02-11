using App.Infrastructure.Iyzico;
using App.Infrastructure.Logging;
using App.Persistance.BackgroundServices;
using App.Persistance.Extensions;
using App.Persistance.Options;
using App.RazorPages.Middlewares;
using App.Services.Extensions;
using App.Services.Services;
using FluentValidation.AspNetCore;
using Iyzipay;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

SerilogConfiguration.Configure(builder.Environment);
builder.Host.UseSerilog();


// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();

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

builder.Services.AddHttpClient();

builder.Services.AddHostedService<PingService>();

//Ödeme işlemleri oluşturma DI
builder.Services.AddScoped<GeneralPayment>();

builder.Services.AddScoped<OrderMail>();



//Iyzico Configuration
builder.Services.AddSingleton(new Options
{
    ApiKey = "sandbox-nrVdXISX9rIxw1r2HqUwy5YWNapjFhJ3",
    SecretKey = "sandbox-R69TnyCBCuyc4A94GGTcI2y5oVmrirVS",
    BaseUrl = "https://sandbox-api.iyzipay.com"
});
builder.Services.AddScoped<IyzicoService>();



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

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


builder.Services.AddAuthentication("AdminScheme")
    .AddCookie("AdminScheme", options =>
    {
        options.Cookie.Name = "MorlidocomAdmin";
        options.LoginPath = "/admin/login";
        options.LogoutPath = "/admin/logout";
        options.AccessDeniedPath = "/Admin/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(5);
        options.SlidingExpiration = true;
    });


builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "Morlidocom"; // Tek cookie
    options.LoginPath = "/User/Login";   // Default login sayfası
    options.LogoutPath = "/User/Logout";
    options.AccessDeniedPath = "/User/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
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



app.UseStaticFiles();  // wwwroot çalışır



app.UseRouting();

app.UseMiddleware<NotFoundMiddleware>();

//For Cart Session Middleware
app.UseMiddleware<CartSessionMiddleware>();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapRazorPages();


app.MapControllerRoute(
    name: "sitemap",
    pattern: "sitemap.xml",
    defaults: new { controller = "Sitemap", action = "Generate" });

app.MapControllerRoute(
    name: "productfeed",
    pattern: "product-feed.xml",
    defaults: new { controller = "ProductFeed", action = "Generate" });



app.MapControllers();

app.Run();