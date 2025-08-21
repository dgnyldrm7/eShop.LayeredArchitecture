using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class AllProductsForSiteViewComponent : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
