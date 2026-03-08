using App.Core.DTOs.Order;
using App.Core.DTOs.Payment;
using App.Core.DTOs.User;
using App.Core.Entities.PromotionManagment;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Infrastructure.User;
using App.Services.Services.User;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.RazorPages.Pages
{
    [IgnoreAntiforgeryToken]
    public class CardModel : PageModel
    {
        private readonly ICartItemService _cartItemService;
        private readonly ICouponService _couponService;
        private readonly ICartService _cartService;
        private readonly IProductPriceService productPriceService;
        private readonly IProductAttributeOption productAttributeOption;
        private readonly IProductAttributeValue productAttributeValue;
        private readonly IOrderSummary orderSummary;
        private readonly IProductService productService;
        private readonly UserService userService;
        private readonly IAddressService addressService;
        private readonly IOrderService orderService;
        private readonly ILogger<CardModel> logger;

        private readonly IAllCouponService allCouponService;

        public CardModel(ICartItemService cartItemService, ICouponService couponService, IProductPriceService productPriceService, IProductAttributeOption productAttributeOption, IOrderSummary orderSummary, IAllCouponService allCouponService, ICartService cartService, IProductAttributeValue productAttributeValue, IProductService productService, UserService userService, IAddressService addressService, IOrderService orderService, ILogger<CardModel> logger)
        {
            _cartItemService = cartItemService;
            _couponService = couponService;
            this.productPriceService = productPriceService;
            this.productAttributeOption = productAttributeOption;
            this.orderSummary = orderSummary;
            this.allCouponService = allCouponService;
            _cartService = cartService;
            this.productAttributeValue = productAttributeValue;
            this.productService = productService;
            this.userService = userService;
            this.addressService = addressService;
            this.orderService = orderService;
            this.logger = logger;
        }


        public List<OrderSummaryDto> Items { get; set; } = new();


        [BindProperty]
        public int CartItemId { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Step { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Id { get; set; }

        [BindProperty(SupportsGet = true)]
        public int ItemCount { get; set; }


        [BindProperty(SupportsGet = true)]
        public List<SuggProductDto> SuggProductDto { get; set; }

        [BindProperty]
        public string EnteredCoupon { get; set; }

        [BindProperty]
        public decimal CurrentSubtotal { get; set; }

        [BindProperty]
        public decimal CurrentTotal { get; set; }

        [BindProperty]
        public decimal DiscountAmount { get; set; }

        [BindProperty]
        public string AppliedCouponCode { get; set; }

        [BindProperty]
        public decimal CargoFee { get; set; }

        [BindProperty]
        public bool HasCoupon { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Coupon { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool IsUserLoggedIn { get; set; }

        [BindProperty]
        public bool IsFirstOrder { get; set; }



        // CardModel içine eklenecek Property'ler
        [BindProperty(SupportsGet = true)]
        public bool IsQuickBuy { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? QuickBuyProductId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? QuickBuyQuantity { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? QuickBuyAttributeId { get; set; }






        //Bu eski yapı!
        [BindProperty(SupportsGet = true)]
        public List<AddressDto> SavedAddresses { get; set; }


        //Bu yeni yapı!
        [BindProperty]
        public AddressRequestInputDto AddressRequestInput { get; set; }



        public async Task<IActionResult> OnGet()
        {
            logger.LogInformation("Checkout sayfasına girildi");

            var sessionId = Request.Cookies["Morlido_Cart_SessionID"];

            logger.LogInformation(
                "Cart session alındı | SessionId: {SessionId} | Coupon: {Coupon}",
                sessionId,
                Coupon
            );

            if (!string.IsNullOrEmpty(Coupon))
                EnteredCoupon = Coupon;

            if (!string.IsNullOrEmpty(Id))
            {
                ViewData["CheckoutId"] = Id;
                AddressRequestInput = new AddressRequestInputDto();

                logger.LogInformation("CheckoutId bulundu | CheckoutId: {CheckoutId}", Id);
            }

            IsUserLoggedIn = User.Identity?.IsAuthenticated == true;

            logger.LogInformation("Kullanıcı giriş durumu | IsAuthenticated: {IsAuthenticated}", IsUserLoggedIn);

            if (IsUserLoggedIn)
            {
                var user = await userService.GetCurrentUserAsync();

                logger.LogInformation("Giriş yapan kullanıcı | UserId: {UserId}", user!.Id);

                var addressResult = await addressService.GetUserAddressesAsync(user.Id);

                logger.LogInformation("Kullanıcı adresleri alındı | AddressCount: {Count}", addressResult.Data?.Count() ?? 0);

                if (addressResult.isSuccess && addressResult.Data != null)
                    SavedAddresses = addressResult.Data.ToList();

                var usersOrder = await orderService.GetOrdersByUserIdAsync(user.Id);

                IsFirstOrder = !usersOrder.Any();

                logger.LogInformation("Sipariş geçmişi kontrol edildi | IsFirstOrder: {IsFirstOrder} | OrderCount: {OrderCount}", IsFirstOrder, usersOrder.Count());
            }

            // --- ÖNERİLEN ÜRÜNLER KISMI (Ortak) ---
            var data = await productService.GetAllProductsAsync();

            logger.LogInformation("Önerilen ürünler hazırlanıyor | TotalProductCount: {Count}", data.Count());

            SuggProductDto = data
                .OrderBy(x => Guid.NewGuid())
                .Select(x => new SuggProductDto
                {
                    ProductId = x.Id,
                    Name = x.Name,
                    Slug = x.Slug,
                    FirstPhotoUrl = x.FirstPhotoUrl,
                    CategoryId = x.CategoryId,
                    Price = (x.AttributePrices != null && x.AttributePrices.Any())
                        ? x.AttributePrices.Min(a => a.Price)
                        : x.DiscountPrice
                })
                .ToList();

            // =====================================================================
            // QUICK BUY (HEMEN SATIN AL) SENARYOSU
            // =====================================================================
            if (IsQuickBuy && QuickBuyProductId.HasValue && QuickBuyQuantity.HasValue)
            {
                logger.LogInformation("Hemen Satın Al (Quick Buy) akışı başlatıldı. ProductId: {ProductId}", QuickBuyProductId.Value);

                var product = await productService.GetProductByIdAsync(QuickBuyProductId.Value);

                if (product != null)
                {
                    // Fiyat Belirleme
                    decimal unitPrice = product.DiscountPrice > 0 ? product.DiscountPrice : product.RegularPrice;
                    string attributeValueStr = "";

                    // Eğer Varyant(Ölçü vs.) seçildiyse:
                    if (QuickBuyAttributeId.HasValue)
                    {
                        // 1. Ölçü Fiyatını Getir (ProductAttributePrice servisi üzerinden - doğrudan DbContext de kullanılabilir)
                        // Senin yapında IProductPriceService var gibi görünüyor, onu kullanacağız.
                        var priceQuery = await productPriceService.GetProductPriceQueryableAsync();

                        var attrPrice = await priceQuery
                            .FirstOrDefaultAsync(ap => ap.ProductId == QuickBuyProductId.Value && ap.ProductAttributeOptionId == QuickBuyAttributeId.Value);

                        if (attrPrice != null && attrPrice.Price > 0)
                        {
                            unitPrice = attrPrice.Price; // Ana fiyatı eziyoruz
                        }

                        // 2. Ölçü Adını (Örn: "160x120 cm") Getir
                        var attrValueQuery = await productAttributeValue.GetProductAttributeValueQueryableAsync();
                        var attrValue = await attrValueQuery
                            .Include(v => v.ProductAttributeOption)
                            .FirstOrDefaultAsync(v => v.ProductId == QuickBuyProductId.Value && v.ProductAttributeOptionId == QuickBuyAttributeId.Value);

                        if (attrValue != null)
                        {
                            attributeValueStr = attrValue.ProductAttributeOption?.Value ?? "";
                        }
                    }

                    // Sepet görünümünü tekil ürünle ez
                    Items = new List<OrderSummaryDto>
            {
                new OrderSummaryDto
                {
                    CartItemId = 0, // Sanal ID
                    ProductId = product.Id,
                    Quantity = QuickBuyQuantity.Value,
                    UnitPrice = unitPrice,
                    RegularPrice = unitPrice,
                    DiscountPrice = unitPrice,
                    Slug = product.Slug,
                    Name = product.Name,
                    FirstPhotoUrl = product.FirstPhotoUrl,
                    CategoryName = product.Category?.Name ?? "",
                    AttributeOptionValue = attributeValueStr
                }
            };

                    ItemCount = 1;
                    CurrentSubtotal = unitPrice * QuickBuyQuantity.Value;

                    // Kargo Kuralı
                    CargoFee = CurrentSubtotal < 500 ? 85.00m : 0m;

                    decimal totalDiscount = 0m;
                    decimal runningTotal = CurrentSubtotal;

                    if (IsFirstOrder && runningTotal > 0)
                    {
                        const decimal firstOrderDiscountRate = 0.10m;
                        var firstOrderDiscount = runningTotal * firstOrderDiscountRate;

                        totalDiscount += firstOrderDiscount;
                        runningTotal -= firstOrderDiscount;

                        logger.LogInformation("Quick Buy - İlk sipariş indirimi uygulandı | Discount: {Discount}", firstOrderDiscount);
                    }

                    runningTotal += CargoFee;
                    runningTotal = Math.Max(runningTotal, 0);
                    if (runningTotal == 0) runningTotal = 1;

                    CurrentTotal = runningTotal;
                    DiscountAmount = totalDiscount;
                    AppliedCouponCode = null;
                    HasCoupon = false;

                    logger.LogInformation("Quick Buy hesaplama tamamlandı | FinalTotal: {FinalTotal}", CurrentTotal);

                    return Page();
                }
            }
            // =====================================================================


            // --- MEVCUT NORMAL SEPET SENARYOSU ---
            var summary = await _cartService.GetCartSummaryAsync(sessionId, Coupon);
            var cartItems = await _cartItemService.GetAllCartItemsAsync();

            logger.LogInformation("Sepet ürünleri alındı | ItemCount: {ItemCount}", cartItems.Count());

            var productIds = cartItems.Select(ci => ci.ProductId).ToList();

            var attributeValues = await (await productAttributeValue.GetProductAttributeValueQueryableAsync())
                .Where(v => productIds.Contains(v.ProductId))
                .Include(v => v.ProductAttribute)
                .Include(v => v.ProductAttributeOption)
                .ToListAsync();

            Items = cartItems.Select(ci =>
            {
                var selectedAttr = attributeValues
                    .FirstOrDefault(v => v.ProductAttributeOptionId == ci.ProductAttributeOptionId);

                return new OrderSummaryDto
                {
                    CartItemId = ci.Id,
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.UnitPrice,
                    RegularPrice = ci.UnitPrice,
                    DiscountPrice = ci.UnitPrice,
                    Slug = ci.Product.Slug,
                    Name = ci.Product.Name,
                    FirstPhotoUrl = ci.Product.FirstPhotoUrl,
                    CategoryName = ci.Product.Category?.Name ?? "",
                    AttributeOptionValue = selectedAttr?.ProductAttributeOption?.Value
                };
            }).ToList();

            AppliedCouponCode = summary.CouponCode;
            CargoFee = summary.CargoFee;
            HasCoupon = summary.HasCoupon;

            CurrentSubtotal = summary.Subtotal;
            ItemCount = Items.Count;

            logger.LogInformation(
                "Sepet özeti | Subtotal: {Subtotal} | HasCoupon: {HasCoupon} | CouponCode: {CouponCode} | CargoFee: {CargoFee}",
                CurrentSubtotal, HasCoupon, AppliedCouponCode, CargoFee);

            decimal normalTotalDiscount = 0m;
            decimal normalRunningTotal = CurrentSubtotal;

            if (HasCoupon && summary.DiscountAmount > 0)
            {
                var couponDiscount = Math.Min(summary.DiscountAmount, normalRunningTotal);
                normalTotalDiscount += couponDiscount;
                normalRunningTotal -= couponDiscount;
            }
            else if (IsFirstOrder && normalRunningTotal > 0)
            {
                const decimal firstOrderDiscountRate = 0.10m;
                var firstOrderDiscount = normalRunningTotal * firstOrderDiscountRate;
                normalTotalDiscount += firstOrderDiscount;
                normalRunningTotal -= firstOrderDiscount;
            }

            normalRunningTotal += CargoFee;
            normalRunningTotal = Math.Max(normalRunningTotal, 0);

            if (normalRunningTotal == 0)
            {
                normalRunningTotal = 1;
            }

            CurrentTotal = normalRunningTotal;
            DiscountAmount = normalTotalDiscount;

            return Page();
        }



        //Eğer loginse ilgili user; TC zorunluluğunu kaldıralım!
        public IActionResult OnPostAddress()
        {

            bool isLoggedIn = (bool)User.Identity?.IsAuthenticated!;

            if(isLoggedIn)
            {
                ModelState.Remove("AddressRequestInputDto.Tc");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // JSON olarak localStorage için döndürelim
            return new JsonResult(AddressRequestInput);
        }





        public async Task<IActionResult> OnPostApplyCouponAsync(string couponCode)
        {
            if (string.IsNullOrWhiteSpace(couponCode))
                return new JsonResult(new { success = false, message = "Kupon kodu boş olamaz." });

            var sessionId = Request.Cookies["Morlido_Cart_SessionID"];

            // Kupon doğrulama
            var couponCheck = await allCouponService.CheckCouponExists(couponCode);

            if (!couponCheck.isSuccess)
                return new JsonResult(new { success = false, message = couponCheck.Message });

            var coupon = couponCheck.Data as Coupon;

            if (coupon == null || !coupon.IsActive || coupon.EndDate < DateTime.Now)
                return new JsonResult(new { success = false, message = "Bu kuponun kullanım süresi dolmuş veya geçersiz." });

            // Yeni summary (Kuponlu hesaplama)
            var summary = await _cartService.GetCartSummaryAsync(sessionId, couponCode);

            return new JsonResult(new
            {
                success = true,
                message = $"'{couponCode}' kuponu başarıyla uygulandı!", // Popup'ta görünecek mesaj
                subtotal = summary.Subtotal,
                discount = summary.DiscountAmount,
                cargo = summary.CargoFee,
                total = summary.Total,
                coupon = summary.CouponCode
            });
        }








        //Septten (satır'da) ürünü silmek için. (Genel sepet temizliği değildir!)
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _cartItemService.DeleteCartItemAsync(id);

            return new JsonResult(new { success = true });
        }



    }


    public class SuggProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string FirstPhotoUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
