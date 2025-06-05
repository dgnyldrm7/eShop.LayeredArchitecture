using App.Core.Interfaces.Services.ContentManagement;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.SellerManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.Services.Email;
using App.Core.Interfaces.Services;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Settings;
using App.Persistance.UnitOfWork;
using App.Services.Services.ContentManagement;
using App.Services.Services.Order;
using App.Services.Services.Product;
using App.Services.Services.Promotion;
using App.Services.Services.Seller;
using App.Services.Services.User;
using App.Services.Services.Email;
using App.Services.Services;
using App.Services.Validations.User;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using App.Infrastructure.User;

namespace App.Services.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddServiceDIContainer(this WebApplicationBuilder builder)
        {
            // ProductManagement
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IProductPhotoService, ProductPhotoService>();
            builder.Services.AddScoped<IAnswerService, AnswerService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<ICommentService, CommentService>();
            builder.Services.AddScoped<IRatingService, RatingService>();
            builder.Services.AddScoped<IQuestionService, QuestionService>();            // UserManagement
            builder.Services.AddScoped<IAppUserService, AppUserService>();
            builder.Services.AddScoped<IAppRoleService, AppRoleService>();
            builder.Services.AddScoped<IAddressService, AddressService>();
            builder.Services.AddScoped<IFavoriteService, FavoriteService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<ICartItemService, CartItemService>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            // Email Service
            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
            builder.Services.AddScoped<IEmailService, EmailService>();

            // OrderManagement
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IOrderItemService, OrderItemService>();
            builder.Services.AddScoped<IShippingService, ShippingService>();
            builder.Services.AddScoped<ITransactionService, TransactionService>();            // SelerManagement
            builder.Services.AddScoped<IContactService, ContactService>();            // ContentManagement
            builder.Services.AddScoped<IHeroSliderService, HeroSliderService>();
            builder.Services.AddScoped<IPopularItemService, PopularItemService>();
            builder.Services.AddScoped<ICampaignBannerService, CampaignBannerService>();

            // AutoMapper
            builder.Services.AddAutoMapper(typeof(App.Services.Mappings.AppMapping));

            // UnitOfWork
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();// FluentValidation
            builder.Services.AddValidatorsFromAssemblyContaining<LoginDtoValidator>();

            //PromotionManagement
            builder.Services.AddScoped<ICouponService, PromotionService>();

            //UserService
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<UserService>();
        }
    }
}