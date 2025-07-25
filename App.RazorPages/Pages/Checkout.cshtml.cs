using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using App.Infrastructure.Iyzico;
using Iyzipay.Model;
using App.Services.Services;

namespace App.RazorPages.Pages
{
    public class CheckoutModel : PageModel
    {
        private readonly IyzicoService _iyzicoService;
        private readonly GeneralPayment generalPayment;

        public CheckoutModel(IyzicoService iyzicoService, GeneralPayment generalPayment)
        {
            _iyzicoService = iyzicoService;
            this.generalPayment = generalPayment;
        }

        // Sepet detaylarý vs.
        public List<CartItemModel> CartItems { get; set; } = new();
        public decimal? TotalPrice { get; set; }

        // Form postu için
        [BindProperty]
        public PaymentResultModel PaymentResult { get; set; } = new();

        public void OnGet()
        {
            // Örnek sepet verisi
            CartItems = new List<CartItemModel>
            {
                new CartItemModel { Product = new ProductModel { Name = "test veri", RegularPrice = 150 }, Quantity = 3 }
            };

            TotalPrice = CartItems.Sum(x => x.Product!.RegularPrice * x.Quantity);
        }

        public async Task<IActionResult> OnPostPayAsync()
        {
            var result = await _iyzicoService.MakeTestPayment();

            PaymentResult.Status = result.Status;
            PaymentResult.ConversationId = result.ConversationId;
            PaymentResult.ErrorMessage = result.ErrorMessage;

            if (result.Status == "success")
            {
                // baþarýlý ödeme iþlemleri
                TempData["PaymentMessage"] = "Ödeme baþarýlý!";

                //SIPARIS SERVICE'i burada çaðýralým. Bütün her yeri oluþturur!
                await generalPayment.PaymentTransactionAsync();

                return RedirectToPage("Checkout");
            }

            // hata durumlarý
            TempData["PaymentError"] = result.ErrorMessage ?? "Ödeme baþarýsýz oldu.";
            return Page();
        }
    }

    // DTO modeller
    public class CartItemModel
    {
        public ProductModel? Product { get; set; }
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
