using App.Core.Interfaces.Services;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.Email;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.ReturnRequestManagment;
using App.Core.Interfaces.Services.SellerManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Settings;
using App.Infrastructure.User;
using App.Persistance.UnitOfWork;
using App.Services.Services;
using App.Services.Services.Attributes;
using App.Services.Services.Email;
using App.Services.Services.Order;
using App.Services.Services.Product;
using App.Services.Services.ProductManagmentService;
using App.Services.Services.Promotion;
using App.Services.Services.ReturnReq;
using App.Services.Services.Seller;
using App.Services.Services.User;
using App.Services.Validations.User;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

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
            builder.Services.AddScoped<IQuestionService, QuestionService>();            
            // UserManagement
            builder.Services.AddScoped<IAppUserService, AppUserService>();
            builder.Services.AddScoped<IAppRoleService, AppRoleService>();
            builder.Services.AddScoped<IAddressService, AddressService>();
            builder.Services.AddScoped<IFavoriteService, FavoriteService>();
            builder.Services.AddScoped<ICartService, CartService>();
            builder.Services.AddScoped<ICartItemService, CartItemService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ISubscriberService, SubscriberService>();

            //AttributeManagement
            builder.Services.AddScoped<IAddProductService, AddProductService>();
            builder.Services.AddScoped<IProductAttributeOption, ProductAttributeOptionService>();
            builder.Services.AddScoped<IProductAttribute, ProductAttributeService>();
            builder.Services.AddScoped<IProductAttributeValue, ProductAttributeValueService>();
            builder.Services.AddScoped<IProductPriceService, ProductPriceService>();


            // Email Service
            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
            builder.Services.AddScoped<IEmailService, EmailService>();

            // OrderManagement
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IOrderItemService, OrderItemService>();
            builder.Services.AddScoped<IShippingService, ShippingService>();
            builder.Services.AddScoped<ITransactionService, TransactionService>();
            builder.Services.AddScoped<IOrderSummary, OrderSummary>(); //Order Summary

            // SelerManagement
            builder.Services.AddScoped<IContactService, ContactService>();            // UnitOfWork
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();            // FluentValidation
            builder.Services.AddValidatorsFromAssemblyContaining<LoginDtoValidator>();
            builder.Services.AddScoped<StatisticsService>();

            //PromotionManagement
            builder.Services.AddScoped<ICouponService, PromotionService>(); //Kullanıma kapatılması lazım!
            builder.Services.AddScoped<IAllCouponService, AllCouponService>(); //kullanıma yeni başlanacak service!
            builder.Services.AddScoped<IUserCoupon, UserCouponService>();


            //UserService
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<UserService>();


            builder.Services.AddScoped<IExternalConstant, ExternalConstantService>();

            //ReturnRequest Service
            builder.Services.AddScoped<IReturnRequestService, ReturnRequestService>();


        }
    }
}