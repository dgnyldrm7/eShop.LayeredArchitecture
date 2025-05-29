using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
