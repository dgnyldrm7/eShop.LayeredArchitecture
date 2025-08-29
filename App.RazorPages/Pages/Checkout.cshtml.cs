using App.Core.DTOs;
using App.Core.DTOs.Order;
using App.Core.DTOs.User;
using App.Core.Entities.PromotionManagment;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Infrastructure.Iyzico;
using App.Infrastructure.User;
using App.Services.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    public class CheckoutModel : PageModel
    {
        private readonly IyzicoService _iyzicoService;
        private readonly GeneralPayment _generalPayment;
        private readonly ICartService _cartService;
        private readonly UserService _userService;
        private readonly IOrderSummary orderSummary;
        private readonly IAllCouponService allCouponService;
        private readonly IAddressService addressService;

        public CheckoutModel(
            IyzicoService iyzicoService,
            GeneralPayment generalPayment,
            ICartService cartService,
            UserService userService,
            IOrderSummary orderSummary,
            IAllCouponService allCouponService,
            IAddressService addressService)
        {
            _iyzicoService = iyzicoService;
            _generalPayment = generalPayment;
            _cartService = cartService;
            _userService = userService;
            this.orderSummary = orderSummary;
            this.allCouponService = allCouponService;
            this.addressService = addressService;
        }

        public List<OrderSummaryDto> Items { get; set; } = new();

        [BindProperty]
        public decimal Subtotal { get; set; }

        [BindProperty]
        public decimal TotalPrice { get; set; }

        [BindProperty]
        public decimal DiscountAmount { get; set; }


        [BindProperty]
        public PaymentResultModel PaymentResult { get; set; } = new();


        [BindProperty]
        public ShippingInputModelDto ShippingInfo { get; set; } = new();


        [BindProperty]
        public string? CouponCode { get; set; }


        public bool IsCouponValid { get; set; }

        public string? CouponMessage { get; set; }


        public List<AddressDto> SavedAddresses { get; set; } = new();


        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
            {
                TempData["PaymentError"] = "Kullanýcý bulunamadý.";
                return RedirectToPage("/Account/Login");
            }

            Items = await orderSummary.GetOrderSummaryAsync();
            if (Items == null || !Items.Any())
            {
                TempData["PaymentError"] = "Sepetiniz boþ.";
                return RedirectToPage("/Card");
            }

            Subtotal = Items.Sum(x => x.TotalPrice);
            TotalPrice = Subtotal - DiscountAmount;

            // Kullanýcýnýn kayýtlý adreslerini çek
            var addressResult = await addressService.GetUserAddressesAsync(user.Id);
            if (addressResult.isSuccess && addressResult.Data != null)
                SavedAddresses = addressResult.Data.ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {
            Items = await orderSummary.GetOrderSummaryAsync();
            Subtotal = Items.Sum(x => x.TotalPrice);

            switch (action)
            {
                case "applyCoupon":
                    
                    var _user = await _userService.GetCurrentUserAsync();

                    if (_user == null)
                    {
                        IsCouponValid = false;
                        CouponMessage = "Kullanýcý bulunamadý.";
                        DiscountAmount = 0;
                        TotalPrice = Subtotal;
                        return Page();
                    }

                    if (string.IsNullOrWhiteSpace(CouponCode))
                    {
                        IsCouponValid = false;
                        CouponMessage = "Kupon kodu girilmedi.";
                        DiscountAmount = 0;
                    }
                    else
                    {
                        var readyCoupon = await allCouponService.CheckCouponForCustomer(CouponCode, _user.Id);

                        if (readyCoupon?.isSuccess == true && readyCoupon.Data is Coupon coupon)
                        {
                            IsCouponValid = true;
                            CouponCode = coupon.Code;
                            DiscountAmount = Math.Min(coupon.DiscountAmount, Subtotal);
                            CouponMessage = string.IsNullOrEmpty(readyCoupon.Message)
                                ? "Kupon baþarýyla uygulandý."
                                : readyCoupon.Message;
                        }
                        else
                        {
                            IsCouponValid = false;
                            DiscountAmount = 0;
                            CouponMessage = readyCoupon?.Message ?? "Geçersiz kupon.";
                        }
                    }
                    TotalPrice = Subtotal - DiscountAmount;
                    return Page();

                case "removeCoupon":
                    IsCouponValid = false;
                    CouponCode = null;
                    DiscountAmount = 0;
                    TotalPrice = Subtotal;
                    return Page();

                case "pay":
                    if (!ModelState.IsValid)
                    {
                        // Form validasyon hatalarý
                        TotalPrice = Subtotal - DiscountAmount;
                        return Page();
                    }

                    var user = await _userService.GetCurrentUserAsync();

                    if (user == null)
                    {
                        TempData["PaymentError"] = "Kullanýcý bulunamadý.";
                        return RedirectToPage("/Account/Login");
                    }

                    // Kupon indirimli fiyat korunuyor çünkü hidden input’tan geliyor
                    TotalPrice = Subtotal - DiscountAmount;

                    var result = await _iyzicoService.MakeTestPayment();

                    PaymentResult.Status = result.Status;
                    PaymentResult.ConversationId = result.ConversationId;
                    PaymentResult.ErrorMessage = result.ErrorMessage;

                    if (result.Status == "success")
                    {
                        await _generalPayment.PaymentTransactionAsync(ShippingInfo, TotalPrice);

                        //Kuponu burada tüketelim..
                        if (!string.IsNullOrEmpty(CouponCode))
                        {
                            var readyCoupon = await allCouponService.ConsumeCouponForCustomer(CouponCode, user.Id);

                            if (readyCoupon?.isSuccess == true && readyCoupon.Data is Coupon coupon)
                            {
                                // Kupon kullaným sayýsýný artýr
                                coupon.UsedCount++;

                                // Kullanýcýya atanmýþsa iþaretle
                                var userCoupon = coupon.UserCoupons?.FirstOrDefault(x => x.UserId == user.Id && !x.IsUsed);

                                if (userCoupon != null)
                                {                                    
                                    userCoupon.IsUsed = true;

                                    userCoupon.UsedDate = DateTime.UtcNow.AddHours(3);
                                }
                            }
                        }

                        TempData["OrderSuccess"] = "true";

                        return RedirectToPage("OrderSuccess");
                    }

                    TotalPrice = Subtotal - DiscountAmount;
                    return Page();

                default:
                    return Page();
            }
        }

        // Kupon kaldýr
        public async Task<IActionResult> OnPostRemoveCouponAsync()
        {
            Items = await orderSummary.GetOrderSummaryAsync();
            Subtotal = Items.Sum(x => x.TotalPrice);

            IsCouponValid = false;
            CouponCode = null;
            DiscountAmount = 0;
            TotalPrice = Subtotal;

            return Page();
        }


    }



    public class PaymentResultModel
    {
        public string? Status { get; set; }
        public string? ConversationId { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
