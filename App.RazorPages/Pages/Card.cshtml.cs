using App.Core.DTOs.Order;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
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


        private readonly IAllCouponService allCouponService;

        public CardModel(ICartItemService cartItemService, ICouponService couponService, IProductPriceService productPriceService, IProductAttributeOption productAttributeOption, IOrderSummary orderSummary, IAllCouponService allCouponService)
        {
            _cartItemService = cartItemService;
            _couponService = couponService;
            this.productPriceService = productPriceService;
            this.productAttributeOption = productAttributeOption;
            this.orderSummary = orderSummary;
            this.allCouponService = allCouponService;
        }
        public List<OrderSummaryDto> Items { get; set; } = new();

        [BindProperty]
        public int CartItemId { get; set; }

        public decimal DiscountAmount { get; set; }
        public bool IsCouponValid { get; set; }
        public decimal DiscountPercentage { get; set; }
        public string discountType { get; set; } = string.Empty;
        public Dictionary<int, string> SelectedSizeAttributes { get; set; } = new();





        //Sepet içeriðini görüntülemeve yarar
        public async Task<IActionResult> OnGet()
        {
            Items = await orderSummary.GetOrderSummaryAsync();

            return Page();
        }

        //Septten ürünü silmek için
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _cartItemService.DeleteCartItemAsync(id);

            return new JsonResult(new { success = true });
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






    }
}
