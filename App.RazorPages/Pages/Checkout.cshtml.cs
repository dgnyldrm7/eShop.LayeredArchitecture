using App.Core.DTOs;
using App.Core.DTOs.Order;
using App.Core.Interfaces.Services.OrderManagement;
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
        private readonly IOrderSummary orderSummary;

        public CheckoutModel(
            IyzicoService iyzicoService,
            GeneralPayment generalPayment,
            ICartService cartService,
            UserService userService,
            IOrderSummary orderSummary)
        {
            _iyzicoService = iyzicoService;
            _generalPayment = generalPayment;
            _cartService = cartService;
            _userService = userService;
            this.orderSummary = orderSummary;
        }

        public List<OrderSummaryDto> Items { get; set; } = new(); // <-- CartItems yerine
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
            // Sepet verilerini artýk OrderSummary üzerinden alýyoruz
            Items = await orderSummary.GetOrderSummaryAsync();

            if (Items == null || !Items.Any())
            {
                TempData["PaymentError"] = "Sepetiniz boþ.";
                return RedirectToPage("/Card");
            }

            TotalPrice = Items.Sum(x => x.TotalPrice);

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

                // Sipariþ oluþtur, sepeti boþalt vs.
                await _generalPayment.PaymentTransactionAsync(ShippingInfo);

                TempData["OrderSuccess"] = "true"; // Tek seferlik veri

                return RedirectToPage("OrderSuccess");
            }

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
