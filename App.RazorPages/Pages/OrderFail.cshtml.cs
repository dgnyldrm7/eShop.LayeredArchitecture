using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    // ÇOK ÖNEMLİ: PayTR dışarıdan POST atacağı için CSRF (Antiforgery) korumasını bu sayfa için kapatıyoruz.
    // Yoksa PayTR sayfaya yönlendirirken 400 Bad Request hatası alırsın.
    [IgnoreAntiforgeryToken]
    public class OrderFailModel : PageModel
    {
        public string? MerchantOid { get; set; }
        public string? ErrorMessage { get; set; }

        // Eğer kullanıcı sayfayı yenilerse veya doğrudan URL'ye girerse GET çalışır
        public IActionResult OnGet()
        {
            ErrorMessage = "Ödeme işlemi sırasında bir hata oluştu veya işlem iptal edildi.";
            return Page();
        }

        // PayTR başarısız işlemde buraya POST atar
        public IActionResult OnPost([FromForm(Name = "merchant_oid")] string merchantOid, [FromForm(Name = "err_msg")] string errMsg)
        {
            MerchantOid = merchantOid;

            // PayTR'den gelen hata mesajını alıyoruz (Örn: "Yetersiz Bakiye", "3D Doğrulama Başarısız")
            ErrorMessage = errMsg ?? "Ödeme işlemi bankanız veya ödeme altyapısı tarafından reddedildi.";

            return Page();
        }
    }
}