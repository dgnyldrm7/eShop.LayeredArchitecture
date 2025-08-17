using App.Core.DTOs.Coupon;
using App.Core.DTOs.Order;
using App.Core.Entities.UserManagment;
using App.Core.Enums;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Services.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace App.RazorPages.Pages
{
    [Authorize]
    public class CardModel : PageModel
    {
        private readonly ICartItemService _cartItemService;
        private readonly ICouponService _couponService;
        private readonly IProductPriceService productPriceService;
        private readonly IProductAttributeOption productAttributeOption;
        private readonly IOrderSummary orderSummary;

        public CardModel(ICartItemService cartItemService, ICouponService couponService, IProductPriceService productPriceService, IProductAttributeOption productAttributeOption, IOrderSummary orderSummary)
        {
            _cartItemService = cartItemService;
            _couponService = couponService;
            this.productPriceService = productPriceService;
            this.productAttributeOption = productAttributeOption;
            this.orderSummary = orderSummary;
        }
        public List<OrderSummaryDto> Items { get; set; } = new();

        [BindProperty]
        public int CartItemId { get; set; }

        public decimal DiscountAmount { get; set; }
        public bool IsCouponValid { get; set; }
        public string CouponMessage { get; set; } = string.Empty;
        public decimal DiscountPercentage { get; set; }
        public string discountType { get; set; } = string.Empty;
        public Dictionary<int, string> SelectedSizeAttributes { get; set; } = new();

        [BindProperty]
        public string CouponCode { get; set; } = string.Empty;




        //Sepet içeriðini görüntülemeve kupon kodunu uygulamak için
        public async Task<IActionResult> OnGet(string couponCode)
        {
            Items = await orderSummary.GetOrderSummaryAsync();

            await ApplyCouponIfProvided(couponCode);

            return Page();
        }

        //Septten ürünü silmek için
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _cartItemService.DeleteCartItemAsync(id);

            return new JsonResult(new { success = true });
        }

        //Kupon kodunu uygulamak için
        public async Task<IActionResult> OnPostApplyCouponAsync()
        {
            Items = await orderSummary.GetOrderSummaryAsync();
            await ApplyCouponIfProvided(CouponCode);
            return Page();
        }

        //kuponu kaldýrmak için
        public IActionResult OnPostRemoveCoupon()
        {
            return RedirectToPage("/Card");
        }

        //Sepeti, ödeme sayfasýna yönlendirmek için
        public IActionResult OnPostCheckout()
        {
            var subtotal = Items.Sum(i => i.TotalPrice);
            var total = subtotal - DiscountAmount;
            var checkoutId = Guid.NewGuid();

            var tempKey = "Checkout_" + checkoutId;

            HttpContext.Session.SetString(tempKey, total.ToString(CultureInfo.InvariantCulture));

            return RedirectToPage("/Checkout", new { id = checkoutId });
        }



        // Helper: kupon kontrol ve uygulama
        private async Task ApplyCouponIfProvided(string couponCode)
        {
            if (string.IsNullOrWhiteSpace(couponCode))
                return;

            var coupon = await _couponService.ApplyCouponByCodeAsync(couponCode);
            if (coupon != null)
            {
                var totalAmount = Items.Sum(i => i.TotalPrice);
                decimal discount = 0;
                decimal discountPercentage = 0;

                if (coupon.DiscountType == DiscountType.Amount.ToString())
                {
                    discount = coupon.DiscountAmount;
                    discountPercentage = totalAmount > 0 ? (coupon.DiscountAmount / totalAmount) * 100 : 0;
                }
                else if (coupon.DiscountType == DiscountType.Percentage.ToString())
                {
                    discount = (totalAmount * coupon.DiscountAmount) / 100;
                    discountPercentage = coupon.DiscountAmount;
                }

                var CouponResult = new CouponResultDto
                {
                    CouponCode = couponCode,
                    DiscountAmount = discount,
                    DiscountPercentage = discountPercentage,
                    DiscountType = coupon.DiscountType,
                    IsValid = true,
                    Message = "Kupon baþarýyla uygulandý."
                };
            }
            else
            {
                var CouponResult = new CouponResultDto
                {
                    IsValid = false,
                    Message = "Kupon kodu geçersiz veya kullanýlmýþ."
                };
            }
        }




    }


    public class CouponResultDto
    {
        public string CouponCode { get; set; } = string.Empty;
        public decimal DiscountAmount { get; set; }
        public decimal DiscountPercentage { get; set; }
        public string DiscountType { get; set; } = string.Empty;
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
