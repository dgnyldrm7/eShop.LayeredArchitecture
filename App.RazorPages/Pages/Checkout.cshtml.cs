using App.Core.DTOs;
using App.Core.DTOs.Order;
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

        public CheckoutModel(
            IyzicoService iyzicoService,
            GeneralPayment generalPayment,
            ICartService cartService,
            UserService userService,
            IOrderSummary orderSummary,
            IAllCouponService allCouponService)
        {
            _iyzicoService = iyzicoService;
            _generalPayment = generalPayment;
            _cartService = cartService;
            _userService = userService;
            this.orderSummary = orderSummary;
            this.allCouponService = allCouponService;
        }

        public List<OrderSummaryDto> Items { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DiscountAmount { get; set; }

        [BindProperty]
        public PaymentResultModel PaymentResult { get; set; } = new();

        [BindProperty]
        public ShippingInputModelDto ShippingInfo { get; set; } = new();

        [BindProperty]
        public string? CouponCode { get; set; }

        public bool IsCouponValid { get; set; }
        public string? CouponMessage { get; set; }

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

            return Page();
        }

        public async Task<IActionResult> OnPostPayAsync()
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
            {
                TempData["PaymentError"] = "Kullanýcý bulunamadý.";
                return RedirectToPage("/Account/Login");
            }

            var result = await _iyzicoService.MakeTestPayment();

            PaymentResult.Status = result.Status;
            PaymentResult.ConversationId = result.ConversationId;
            PaymentResult.ErrorMessage = result.ErrorMessage;

            if (result.Status == "success")
            {
                await _generalPayment.PaymentTransactionAsync(ShippingInfo);
                TempData["OrderSuccess"] = "true";
                return RedirectToPage("OrderSuccess");
            }

            return RedirectToPage("Checkout");
        }

        // Kupon uygula
        public async Task<IActionResult> OnPostApplyCouponAsync()
        {
            Items = await orderSummary.GetOrderSummaryAsync();
            Subtotal = Items.Sum(x => x.TotalPrice);

            if (string.IsNullOrWhiteSpace(CouponCode))
            {
                ModelState.AddModelError(nameof(CouponCode), "Kupon kodu zorunludur.");
                TotalPrice = Subtotal;
                return Page();
            }

            var result = await allCouponService.UseCouponForCustomer(CouponCode);

            if (result != null && result.isSuccess)
            {
                var coupon = result.Data as Coupon; // <--- CAST ET!
                if (coupon != null)
                {
                    IsCouponValid = true;
                    CouponCode = coupon.Code;

                    // burada kupon tipine göre indirimi hesapla
                    if (coupon.DiscountAmount > 0)
                        DiscountAmount = coupon.DiscountAmount;
                    else if (coupon.DiscountAmount > 0)
                        DiscountAmount = Subtotal * coupon.DiscountAmount / 100;

                    CouponMessage = result.Message;
                }
            }
            else
            {
                IsCouponValid = false;
                DiscountAmount = 0;
                CouponMessage = result?.Message ?? "Geçersiz kupon.";
            }


            TotalPrice = Subtotal - DiscountAmount;
            return Page();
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
