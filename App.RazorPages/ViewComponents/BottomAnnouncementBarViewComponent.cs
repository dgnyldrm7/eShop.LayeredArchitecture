using App.Core.DTOs;
using App.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.ViewComponents
{
    public class BottomAnnouncementBarViewComponent : ViewComponent
    {
        private readonly IExternalConstant externalConstant;

        public BottomAnnouncementBarViewComponent(IExternalConstant externalConstant)
        {
            this.externalConstant = externalConstant;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {

            var query = await externalConstant.GetExternalConstantsQueryAsync();

            var bar = query.FirstOrDefault(x => x.Id == 4);

            var model = new ExternalConstantDto
            {
                Link = bar.Link,
                Location = bar.Location,
                ImageUrl = bar.ImageUrl,
                ContentText = bar.ContentText,
                IsActive = bar.IsActive
            };

            return View(model);
        }
    }
}
