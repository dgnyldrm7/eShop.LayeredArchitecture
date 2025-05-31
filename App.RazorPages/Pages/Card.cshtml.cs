using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    public class CardModel : PageModel
    {
        private readonly ICartItemService _cartItemService;
        private readonly ICouponService _couponService;

        public CardModel(ICartItemService cartItemService, ICouponService couponService)
        {
            _cartItemService = cartItemService;
            _couponService = couponService;
        }
        public List<CartItem> Items { get; set; } = new();

        [BindProperty]
        public int CartItemId { get; set; }

        public decimal DiscountAmount { get; set; }
        public bool IsCouponValid { get; set; }
        public string CouponMessage { get; set; } = string.Empty;


        [BindProperty]
        public string CouponCode { get; set; } = string.Empty;


        public async Task<IActionResult> OnGet()
        {
            var data = await _cartItemService.GetAllCartItemsAsync();

            Items = data.ToList();

            return Page();
        }



        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _cartItemService.DeleteCartItemAsync(id);

            return new JsonResult(new { success = true });
        }

        public async Task<IActionResult> OnPostApplyCouponAsync()
        {
            var cartItems = await _cartItemService.GetAllCartItemsAsync();
            Items = cartItems.ToList();

            var subtotal = Items.Sum(i => i.TotalPrice);

            var coupon = await _couponService.GetCouponByCodeAsync(CouponCode);

            if (coupon != null)
            {
                DiscountAmount = coupon.DiscountAmount;
                coupon.IsActive = false;
                CouponMessage = "Kupon baþarýyla uygulandý.";
            }
            else
            {
                DiscountAmount = 0;
                IsCouponValid = false;
                CouponMessage = "Kupon kodu kullanýlmýþ veya geçersizdir.";
            }

            return Page();
        }

    }
}
