using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class BannerAndProductsViewComponent : ViewComponent
    {

        public BannerAndProductsViewComponent()
        {
            
        }


        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
