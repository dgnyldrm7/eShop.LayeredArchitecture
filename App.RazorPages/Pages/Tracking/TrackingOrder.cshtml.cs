using App.Core.Entities.OrderManagment;
using App.Core.Interfaces.Services.OrderManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace App.RazorPages.Pages.Tracking
{
    public class TrackingOrderModel : PageModel
    {
        private readonly IShippingService _shippingService;
        public TrackingOrderModel(IShippingService shippingService)
        {
            _shippingService = shippingService;
        }

        [BindProperty]
        [Required(ErrorMessage = "E-posta gereklidir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Sipariş numarası gereklidir.")]
        public string OrderNumber { get; set; }

        [BindProperty(Name = "g-recaptcha-response")]
        public string RecaptchaToken { get; set; }

        public string Message { get; set; }

        //Orders listesi, eğer gerekli ise kullanılabilir
        public List<Order> orders { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var recaptchaPassed = await ValidateRecaptcha(RecaptchaToken);
            if (!recaptchaPassed)
            {
                ModelState.AddModelError(string.Empty, "reCAPTCHA doğrulaması başarısız.");
                return Page();
            }

            var shipping = await _shippingService.GetShippingByTrackingNumberAsync(OrderNumber, Email);

            if (shipping != null)
            {
                // Order listesi doluysa UI’da göstermek üzere assign ediliyor.
                orders = shipping?.Order?.AppUser?.Orders?.ToList() ?? new List<Order>();
                //Message = $"{OrderNumber} nolu siparisine ait bilgileri getirildi.";
            }
            else
            {
                Message = "Siparis bulunamadi. Lutfen bilgilerinizi kontrol edin.";
            }

            return Page();
        }


        private async Task<bool> ValidateRecaptcha(string token)
        {
            var secret = "6LcKxVIrAAAAALRu6WlwHM5mJVxsY6plgY-acTjx"; // Sizin gizli anahtarınız
            using var client = new HttpClient();

            var values = new Dictionary<string, string>
            {
                { "secret", secret },
                { "response", token }
            };

            var content = new FormUrlEncodedContent(values);

            var response = await client.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);

            var json = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<RecaptchaResponse>(json);

            return result.success && result.score >= 0.5;
        }

        private class RecaptchaResponse
        {
            public bool success { get; set; }
            public float score { get; set; }
            public string? action { get; set; }
            public DateTime challenge_ts { get; set; }
            public string? hostname { get; set; }
            public List<string>? error_codes { get; set; }
        }
    }
}
