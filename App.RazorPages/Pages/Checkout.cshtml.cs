using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    public class CheckoutModel : PageModel
    {
        public IActionResult OnGet(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                // Geçersiz ID varsa sepete geri yönlendir
                return RedirectToPage("/Cart");
            }

            // id geçerli, iþlemlere devam edebilirsin
            // Örnek: Session’dan kontrol et, varsa verileri getir

            return Page(); // Checkout.cshtml render edilir
        }
    }
}
