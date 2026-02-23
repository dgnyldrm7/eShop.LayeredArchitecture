using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    public class OrderSuccessModel : PageModel
    {

        public OrderSuccessModel()
        {
            
        }

        public IActionResult OnGet()
        {


            return Page();
        }
    }

}
