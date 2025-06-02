using App.Persistance.Extensions;
using App.Persistance.Options;
using App.Services.Extensions;
using FluentValidation.AspNetCore;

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

app.UseAuthentication();

app.UseAuthorization();

app.MapRazorPages();

app.Run();