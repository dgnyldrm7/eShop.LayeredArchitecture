using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class NavbarViewComponent : ViewComponent
    {

        public IViewComponentResult Invoke()
        {

            // TODO: Sepet ve favori sayılarını buraya ekleyeceksin

            return View();
        }
    }
}
