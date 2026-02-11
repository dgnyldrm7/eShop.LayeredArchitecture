using App.Core.DTOs.User;
using App.Core.Entities.Attributes;
using App.Core.Entities.PromotionManagment;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Infrastructure.User;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class CartService : ICartService
    {
        private readonly ILogger<CartService> _logger;
        private readonly IGenericRepository<Cart> _cartRepository;
        private readonly IGenericRepository<App.Core.Entities.ProductManagment.Product> _productRepository; // Ürünleri almak için repository
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserService userService;
        private readonly IProductPriceService productPriceService;
        private readonly IAllCouponService allCouponService;
        private readonly IProductAttributeOption productAttributeOption;
        private readonly IHttpContextAccessor contextAccessor;
        private readonly IOrderService orderService;

        public CartService(
            IGenericRepository<Cart> cartRepository,
            ILogger<CartService> logger,
            IUnitOfWork unitOfWork,
            UserService userService,
            IGenericRepository<Core.Entities.ProductManagment.Product> productRepository,
            IProductPriceService productPriceService,
            IAllCouponService allCouponService,
            IProductAttributeOption productAttributeOption,
            IHttpContextAccessor contextAccessor,
            IOrderService orderService)
        {
            _cartRepository = cartRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            this.userService = userService;
            _productRepository = productRepository;
            this.productPriceService = productPriceService;
            this.allCouponService = allCouponService;
            this.productAttributeOption = productAttributeOption;
            this.contextAccessor = contextAccessor;
            this.orderService = orderService;
        }

        //Kullanıcının kartını getirir.
        public async Task<IEnumerable<Cart>> GetAllCartsAsync()
        {
            var query = await _cartRepository.GetQueryable();

            var carts = query.Include(x => x.CartItems).ToList();

            return carts;
        }




        public async Task<Cart?> GetCartByIdAsync(int id)
        {
            var cartQuery = await _cartRepository.GetQueryable();

            // 1) cartId ile direkt bul (UPDATE/REMOVE için ideal)
            var cartById = await cartQuery
                .Include(c => c.CartItems)!
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cartById != null)
                return cartById;

            // 2) Kullanıcı login mi?
            var user = await userService.GetCurrentUserAsync();

            if (user != null)
            {
                // Login kullanıcıya ait cart getir
                var userCart = await cartQuery
                    .Include(c => c.CartItems)!
                    .ThenInclude(ci => ci.Product)
                    .FirstOrDefaultAsync(c => c.UserId == user.Id);

                if (userCart != null)
                    return userCart;

                // Yoksa yeni user cart oluştur
                userCart = new Cart
                {
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItem>()
                };

                _cartRepository.Add(userCart);
                await _unitOfWork.SaveChangesAsync();

                return userCart;
            }

            // 3) Login değil → Guest mi?
            var sessionId = contextAccessor.HttpContext!.Request.Cookies["Morlido_Cart_SessionID"];

            if (string.IsNullOrEmpty(sessionId))
                return null;

            var guestCart = await cartQuery
                .Include(c => c.CartItems)!
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.CartSessionId == sessionId);

            return guestCart;
        }






        /// <summary>
        /// Sepete ürün ekler. Eğer kullanıcı giriş yapmamışsa UnauthorizedAccessException fırlatır. ProductId ile belirtilen ürün sepete eklenir. Eğer sepet yoksa yeni bir sepet oluşturulur.
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        /// <exception cref="UnauthorizedAccessException"></exception>
        /// <exception cref="Exception"></exception>
        public async Task AddCartAsync(int productId, int? optionId = null, decimal? price = null, int quantity = 1)
        {
            var user = await userService.GetCurrentUserAsync();
            if (user == null)
                throw new UnauthorizedAccessException("Kullanıcı giriş yapmamış.");

            var cartQuery = await _cartRepository.GetQueryable();
            var cart = await cartQuery
                .Include(c => c.AppUser)
                .Include(c => c.CartItems)!
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(c => c.AppUser!.Id == user.Id);

            var isNewCart = false;
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItem>()
                };
                _cartRepository.Add(cart);
                isNewCart = true;
            }

            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                throw new Exception("Ürün bulunamadı.");

            var existingItem = cart.CartItems!
                .FirstOrDefault(ci => ci.ProductId == productId && ci.ProductAttributeOptionId == optionId);

            decimal unitPrice;

            // 1️- Eğer optionId varsa her zaman productPriceService kullan
            if (optionId.HasValue)
            {
                var productAttributePrice = await productPriceService.GetPriceAsync(productId, optionId.Value);
                unitPrice = productAttributePrice ?? product.DiscountPrice;
            }
            else
            {
                // 2️- OptionId yoksa Discount kullan
                unitPrice = product.DiscountPrice;
                
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UnitPrice = unitPrice;
                existingItem.TotalPrice = existingItem.Quantity * unitPrice;
            }
            else
            {
                cart.CartItems!.Add(new CartItem
                {
                    ProductId = productId,
                    ProductAttributeOptionId = optionId,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = unitPrice * quantity
                });
            }

            if (!isNewCart)
                _cartRepository.Update(cart);

            await _unitOfWork.SaveChangesAsync();
        }


        public async Task UpdateCartAsync(Cart cart)
        {
            _cartRepository.Update(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        //Müşterinin sepetini/cart'ını komple siler. CartItemler de direkt silinir!
        // Müşterinin sepetini tamamen siler (Login + Guest)
        // CartItem'ler de otomatik ya da manuel silinir
        public async Task DeleteCartAsync(string? userId, string? sessionId)
        {
            var cartQuery = await GetQueryableCartsAsync();

            Cart? cart = null;

            // 1) LOGIN KULLANICI → UserId'den bul
            if (!string.IsNullOrEmpty(userId))
            {
                cart = await cartQuery
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId);
            }
            // 2) GUEST KULLANICI → SessionId'den bul
            else if (!string.IsNullOrEmpty(sessionId))
            {
                cart = await cartQuery
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.CartSessionId == sessionId);
            }

            // 3) Sepet bulunamadı
            if (cart == null)
                return;

            // 5) Cart sil
            _cartRepository.Delete(cart.Id);

            // 6) Save
            await _unitOfWork.SaveChangesAsync();
        }



        public Task<IQueryable<Cart>> GetQueryableCartsAsync()
        {
            return _cartRepository.GetQueryable();
        }


        //İlgili kullanıcının ıd'sine göre cartını getirir!
        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            var query = await GetQueryableCartsAsync();

            var usersCart = await query.Where(x => x.UserId == userId).FirstOrDefaultAsync();

            return usersCart;
        }

        public async Task AddGuestCartAsync(string sessionId, int productId, int? optionId, decimal? price, int quantity)
        {
            var cart = await (await _cartRepository.GetQueryable())
                .Include(x => x.CartItems)
                .FirstOrDefaultAsync(x => x.CartSessionId == sessionId);

            if (cart == null)
            {
                cart = new Cart
                {
                    CartSessionId = sessionId,
                    CreatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItem>(),
                    AppUser = null
                };

                _cartRepository.Add(cart);
                await _unitOfWork.SaveChangesAsync();
            }

            var existingItem = cart.CartItems
                .FirstOrDefault(x => x.ProductId == productId &&
                                     x.ProductAttributeOptionId == optionId);

            decimal unitPrice = price ?? 0;

            if (existingItem == null)
            {
                cart.CartItems.Add(new CartItem
                {
                    ProductId = productId,
                    ProductAttributeOptionId = optionId,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = unitPrice * quantity
                });
            }
            else
            {
                existingItem.Quantity += quantity;
                existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
            }

            _cartRepository.Update(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task MergeGuestCartAsync(string userId, string sessionId)
        {
            // Guest cart bul
            var guestCart = await (await _cartRepository.GetQueryable())
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.CartSessionId == sessionId);

            if (guestCart == null)
                return;

            // Kullanıcının cartı var mı?
            var userCart = await(await _cartRepository.GetQueryable())
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            // Eğer user cart yoksa guest cart'ı user cart yap
            if (userCart == null)
            {
                guestCart.UserId = userId;
                guestCart.CartSessionId = null;
                await _unitOfWork.SaveChangesAsync();
                return;
            }

            // Eğer user cart VARSA → ürünleri merge et
            foreach (var item in guestCart.CartItems)
            {
                var existing = userCart.CartItems
                    .FirstOrDefault(x =>
                        x.ProductId == item.ProductId &&
                        x.ProductAttributeOptionId == item.ProductAttributeOptionId
                    );

                if (existing == null)
                {
                    userCart.CartItems.Add(new CartItem
                    {
                        ProductId = item.ProductId,
                        ProductAttributeOptionId = item.ProductAttributeOptionId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        TotalPrice = item.TotalPrice
                    });
                }
                else
                {
                    existing.Quantity += item.Quantity;
                    existing.TotalPrice = existing.UnitPrice * existing.Quantity;
                }
            }

            // Guest cart silinir
            _cartRepository.Delete(guestCart.Id);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Cart?> GetCurrentCartAsync(string? userId, string? sessionId)
        {
            var query = await _cartRepository.GetQueryable();

            Cart? cart = null;

            // 1) LOGIN ise önce userId’e bak
            if (!string.IsNullOrEmpty(userId))
            {
                cart = await query
                    .Include(c => c.CartItems)!
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p.Category)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart != null)
                    return cart;

                // Kullanıcının sepeti yok → guest sepeti varsa merge et
                if (!string.IsNullOrEmpty(sessionId))
                {
                    await MergeGuestCartAsync(userId, sessionId);

                    // Merge sonrası tekrar çek
                    cart = await query
                        .Include(c => c.CartItems)!
                            .ThenInclude(ci => ci.Product)
                                .ThenInclude(p => p.Category)
                        .FirstOrDefaultAsync(c => c.UserId == userId);

                    return cart;
                }

                return null;
            }

            // 2) LOGIN değil → SessionId ile bak
            if (!string.IsNullOrEmpty(sessionId))
            {
                cart = await query
                    .Include(c => c.CartItems)!
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p.Category)
                    .FirstOrDefaultAsync(c => c.CartSessionId == sessionId);

                return cart; // varsa döner, yoksa null döner
            }

            // Ne user ne session → sepet yok
            return null;
        }






        public async Task<CartSummaryDto> GetCartSummaryAsync(string? sessionId, string? couponCode)
        {
            var user = await userService.GetCurrentUserAsync();

            var cart = await GetCurrentCartAsync(user?.Id, sessionId);

            var result = new CartSummaryDto();

            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
                return result;

            result.CartId = cart.Id;

            var items = new List<CartItemSummaryDto>();

            foreach (var ci in cart.CartItems)
            {
                decimal unitPrice;

                // ========== 🔥 Fiyat Hesaplama (Attribute varsa) ==========
                if (ci.ProductAttributeOptionId.HasValue)
                {
                    var attrPrice = await productPriceService.GetPriceAsync(
                        ci.ProductId,
                        ci.ProductAttributeOptionId.Value
                    );

                    unitPrice = attrPrice ?? ci.Product!.DiscountPrice;
                }
                else
                {
                    unitPrice = ci.Product!.DiscountPrice;
                }

                // ========== 🔥 Attribute Value Doğru Çekme ==========

                string attributeValue = null;

                if (ci.ProductAttributeOptionId.HasValue)
                {
                    var optionQuery = await productAttributeOption.GetAttributeOptionQueryableAsync();
                    var optionEntity = await optionQuery
                        .FirstOrDefaultAsync(o => o.Id == ci.ProductAttributeOptionId.Value);

                    attributeValue = optionEntity?.Value;
                }



                // ========== ÜRÜN SATIRINI DOLDUR ==========

                items.Add(new CartItemSummaryDto
                {
                    CartItemId = ci.Id,
                    CartId = ci.CartId,
                    ProductId = ci.ProductId,
                    Slug = ci.Product!.Slug,
                    Name = ci.Product.Name,
                    FirstPhotoUrl = ci.Product.FirstPhotoUrl,
                    CategoryName = ci.Product.Category?.Name ?? "",
                    AttributeOptionValue = attributeValue,
                    UnitPrice = unitPrice,
                    Quantity = ci.Quantity,
                });

            }

            result.Items = items;

            // Ara toplam
            result.Subtotal = items.Sum(x => x.LineTotal);

            // Kargo
            result.CargoFee = result.Subtotal >= 500 ? 0 : 85;

            // Kupon
            result.CouponCode = couponCode;

            if (!string.IsNullOrEmpty(couponCode))
            {
                var couponCheck = await allCouponService.CheckCouponForCustomer(
                    couponCode,
                    user?.Id ?? ""
                );

                if (couponCheck.isSuccess && couponCheck.Data is Coupon coupon)
                {
                    result.HasCoupon = true;

                    if (coupon.DiscountAmount < 1)
                        result.DiscountAmount = result.Subtotal * coupon.DiscountAmount;
                    else
                        result.DiscountAmount = coupon.DiscountAmount;

                    if (result.DiscountAmount > result.Subtotal)
                        result.DiscountAmount = result.Subtotal;
                }
            }

            // Toplam (kupon + kargo sonrası)
            var total = (result.Subtotal - result.DiscountAmount) + result.CargoFee;

            // Minimum tutar kontrolü (kupon sonrası)
            if (total < 1)
                total = 1;

            // İlk sipariş kontrolü
            if (user != null)
            {
                var usersOrders = await orderService.GetOrdersByUserIdAsync(user.Id);

                if (usersOrders.Count() == 0)
                    result.IsFirstOrder = true;
                else
                    result.IsFirstOrder = false;

                if (result.IsFirstOrder)
                {
                    // %10 indirim
                    total = total * 0.90m;

                    // İndirim sonrası tekrar minimum kontrol
                    if (total < 1)
                        total = 1;
                }
                
            }

            // En son TOTAL set edilir
            result.Total = total;

            return result;
        }





        public async Task<Cart?> GetCartBySessionIdAsync(string sessionId)
        {
            var queryTask = await _cartRepository.GetQueryable();
            return await queryTask.FirstOrDefaultAsync(c => c.CartSessionId == sessionId);
        }
    }
}
