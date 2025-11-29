using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class PopularItemsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {   

            return View();
        }
    }
}
