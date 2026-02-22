using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class SliderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
