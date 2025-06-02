using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Services.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    [Authorize]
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

        //Sepet içeriðini görüntülemeve kupon kodunu uygulamak için
        public async Task<IActionResult> OnGet(string couponCode)
        {
            var data = await _cartItemService.GetAllCartItemsAsync();
            Items = data.ToList();

            if (!string.IsNullOrWhiteSpace(couponCode))
            {
                var coupon = await _couponService.ApplyCouponByCodeAsync(couponCode);

                if (coupon != null)
                {
                    DiscountAmount = coupon.DiscountAmount;
                    IsCouponValid = true;
                    CouponMessage = "Kupon baþarýyla uygulandý.";
                    CouponCode = couponCode;
                }
                else
                {
                    IsCouponValid = false;
                    CouponMessage = "Kupon kodu geçersiz veya kullanýlmýþ.";
                }
            }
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
            var carItems = await _cartItemService.GetAllCartItemsAsync();
            Items = carItems.ToList();

            if (string.IsNullOrEmpty(CouponCode))
            {
                CouponMessage = "Kupon kodu boþ olamaz.";
                IsCouponValid = false;
                return Page();
            }

            var coupon = await _couponService.ApplyCouponByCodeAsync(CouponCode);

            if (coupon != null)
            {
                return RedirectToPage("/Card", new { couponCode = CouponCode });
            }

            CouponMessage = "Kupon kodu geçersiz veya kullanýlmýþ.";
            IsCouponValid = false;

            var data = await _cartItemService.GetAllCartItemsAsync();
            Items = data.ToList();

            return Page();
        }

        //kuponu kaldýrmak için
        public IActionResult OnPostRemoveCoupon()
        {
            return RedirectToPage("/Card");
        }




    }
}
