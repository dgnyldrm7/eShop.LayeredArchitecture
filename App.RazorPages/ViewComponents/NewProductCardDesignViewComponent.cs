using App.Core.Entities.ProductManagment;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class NewProductCardDesignViewComponent : ViewComponent
    {
        public NewProductCardDesignViewComponent()
        {
            
        }

        public async Task<IViewComponentResult> InvokeAsync(string mode = "static", int count = 4, int pageSize = 8, string category = null)
        {
            var uid = Guid.NewGuid().ToString("N");

            ViewData["Mode"] = mode;
            ViewData["Count"] = count;
            ViewData["PageSize"] = pageSize;
            ViewData["Category"] = category;
            ViewData["Uid"] = uid;

            return View();
        }

    }
}
