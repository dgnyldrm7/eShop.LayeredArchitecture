using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class SubMenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {

            return View();
        }
    }
}
