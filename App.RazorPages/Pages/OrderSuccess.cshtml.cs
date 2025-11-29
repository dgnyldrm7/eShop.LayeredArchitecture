using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    public class OrderSuccessModel : PageModel
    {

        private readonly IWebHostEnvironment _env;

        public OrderSuccessModel(IWebHostEnvironment env)
        {
            _env = env;
        }


        public string? OrderId { get; set; }

        public IActionResult OnGet()
        {
            string merchantOid = Request.Query["merchant_oid"];

            if (string.IsNullOrEmpty(merchantOid))
                return Redirect("/");

            // doðru yol:
            string folderPath = Path.Combine(_env.WebRootPath, "_payments");
            string tokenFile = Path.Combine(folderPath, merchantOid + "_success.txt");

            if (!System.IO.File.Exists(tokenFile))
                return Redirect("/");

            OrderId = merchantOid;

            System.IO.File.Delete(tokenFile);

            return Page();
        }
    }

}
