using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    public class OrderSuccessModel : PageModel
    {
        public bool IsSuccess { get; set; }

        public IActionResult OnGet()
        {
            if (TempData["OrderSuccess"]?.ToString() == "true")
            {
                IsSuccess = true;
                return Page(); // Artýk bu satýr hata vermez
            }

            // Eðer doðrudan girilmeye çalýþýlýrsa yönlendir:
            return RedirectToPage("Card");
        }
    }
}
