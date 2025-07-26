using App.Core.DTOs;
using App.Core.Interfaces.Services.UserManagement;
using App.Infrastructure.Iyzico;
using App.Infrastructure.User;
using App.Services.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Pages
{
    public class CheckoutModel : PageModel
    {
        private readonly IyzicoService _iyzicoService;
        private readonly GeneralPayment _generalPayment;
        private readonly ICartService _cartService;
        private readonly UserService _userService;

        public CheckoutModel(
            IyzicoService iyzicoService,
            GeneralPayment generalPayment,
            ICartService cartService,
            UserService userService)
        {
            _iyzicoService = iyzicoService;
            _generalPayment = generalPayment;
            _cartService = cartService;
            _userService = userService;
        }

        public List<CartItemModel> CartItems { get; set; } = new();
        public decimal TotalPrice { get; set; }

        [BindProperty]
        public PaymentResultModel PaymentResult { get; set; } = new();

        [BindProperty]
        public ShippingInputModelDto ShippingInfo { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
            {
                TempData["PaymentError"] = "Kullanýcý bulunamadý.";
                return RedirectToPage("/Account/Login");
            }

            var cartQuery = await _cartService.GetQueryableCartsAsync();

            var cart = await cartQuery
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product) // eðer ürün bilgisine de ihtiyaç varsa
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
            {
                TempData["PaymentError"] = "Sepetiniz boþ.";
                return RedirectToPage("/Card");
            }

            CartItems = cart.CartItems
                .Select(ci => new CartItemModel
                {
                    Product = new ProductModel
                    {
                        Name = ci.Product?.Name ?? "",
                        RegularPrice = ci.Product?.RegularPrice ?? 0
                    },
                    Quantity = ci.Quantity
                })
                .ToList();

            TotalPrice = CartItems.Sum(x => x.Product.RegularPrice * x.Quantity);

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
                TempData["PaymentMessage"] = "Ödeme baþarýlý!";

                // Sipariþ oluþtur, sepeti boþalt vs.
                await _generalPayment.PaymentTransactionAsync(ShippingInfo);

                return RedirectToPage("OrderSuccess");
            }

            TempData["PaymentError"] = result.ErrorMessage ?? "Ödeme baþarýsýz oldu.";
            return RedirectToPage("Checkout");
        }
    }

    public class CartItemModel
    {
        public ProductModel Product { get; set; } = new();
        public int Quantity { get; set; }
    }

    public class ProductModel
    {
        public string Name { get; set; } = string.Empty;
        public decimal RegularPrice { get; set; }
    }

    public class PaymentResultModel
    {
        public string? Status { get; set; }
        public string? ConversationId { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
