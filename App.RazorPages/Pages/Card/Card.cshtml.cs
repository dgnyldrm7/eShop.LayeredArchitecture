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

        private readonly IAllCouponService allCouponService;

        public CardModel(ICartItemService cartItemService, ICouponService couponService, IProductPriceService productPriceService, IProductAttributeOption productAttributeOption, IOrderSummary orderSummary, IAllCouponService allCouponService, ICartService cartService, IProductAttributeValue productAttributeValue, IProductService productService, UserService userService, IAddressService addressService)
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






        //Bu eski yapı!
        [BindProperty(SupportsGet = true)]
        public List<AddressDto> SavedAddresses { get; set; }


        //Bu yeni yapı!
        [BindProperty]
        public AddressRequestInputDto AddressRequestInput { get; set; }





        public async Task<IActionResult> OnGet()
        {




            var sessionId = Request.Cookies["Morlido_Cart_SessionID"];

            var summary = await _cartService.GetCartSummaryAsync(sessionId, Coupon);

            if (!string.IsNullOrEmpty(Coupon))
                EnteredCoupon = Coupon;

            // CheckoutId'yi ViewData'ya ata (id query'si property Id'ye bindi)
            if (!string.IsNullOrEmpty(Id))
            {
                ViewData["CheckoutId"] = Id;


                //İlk olarak boş adress oluşturuyoruz!
                AddressRequestInput = new AddressRequestInputDto();
            }

            // Kullanıcı giriş durumu
            IsUserLoggedIn = User.Identity?.IsAuthenticated == true;

            if (IsUserLoggedIn)
            {
                var user = await userService.GetCurrentUserAsync();

                // Kullanıcının kayıtlı adreslerini çek
                var addressResult = await addressService.GetUserAddressesAsync(user!.Id);
                if (addressResult.isSuccess && addressResult.Data != null)
                    SavedAddresses = addressResult.Data.ToList();
            }


            // Step de property'den geliyor (SupportsGet = true)

            var data = await productService.GetAllProductsAsync();

            SuggProductDto = data
                .OrderBy(x => Guid.NewGuid())
                .Select(x => new SuggProductDto
                {
                    ProductId = x.Id,
                    Name = x.Name,
                    Slug = x.Slug,
                    FirstPhotoUrl = x.FirstPhotoUrl,
                    CategoryId = x.CategoryId,

                    // Dinamik fiyat
                    Price = (x.AttributePrices != null && x.AttributePrices.Any())
                        ? x.AttributePrices.Min(a => a.Price)   // varyant varsa → en ucuz attribute fiyatı
                        : x.DiscountPrice                                // varyant yoksa → regular price
                })
                .ToList();


            var cartItems = await _cartItemService.GetAllCartItemsAsync();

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
            DiscountAmount = summary.DiscountAmount;
            CargoFee = summary.CargoFee;
            HasCoupon = summary.HasCoupon;
            CurrentSubtotal = summary.Subtotal;
            CurrentTotal = summary.Total;

            ItemCount = Items.Count;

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
            var user = await userService.GetCurrentUserAsync();

            // Kupon doğrulama
            var couponCheck = await allCouponService.CheckCouponExists(couponCode);

            if (!couponCheck.isSuccess)
                return new JsonResult(new { success = false, message = couponCheck.Message });

            var coupon = couponCheck.Data as Coupon;

            if (!coupon.IsActive || coupon.EndDate < DateTime.Now)
                return new JsonResult(new { success = false, message = "Bu kuponun kullanım süresi dolmuş." });

            // Yeni summary
            var summary = await _cartService.GetCartSummaryAsync(sessionId, couponCode);

            return new JsonResult(new
            {
                success = true,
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
