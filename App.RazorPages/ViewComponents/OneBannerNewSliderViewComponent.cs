using App.Core.DTOs;
using App.Core.Entities;
using App.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.ViewComponents
{
    public class OneBannerNewSliderViewComponent : ViewComponent
    {

        private readonly IExternalConstant externalConstant;
        public OneBannerNewSliderViewComponent(IExternalConstant externalConstant)
        {
            this.externalConstant = externalConstant;
        }


        public async Task<IViewComponentResult> InvokeAsync()
        {
            var allConstants = await externalConstant.GetExternalConstantsQueryAsync();

            var dtoList = allConstants.Select(c => new ExternalConstantDto
            {
                Location = c.Location,
                ContentText = c.ContentText,
                Link = c.Link,
                ImageUrl = c.ImageUrl,
                IsActive = c.IsActive
            }).ToList();

            var model = new ComesFromMain
            {
                Start = dtoList.ElementAtOrDefault(0),
                Mid = dtoList.ElementAtOrDefault(1),
                End = dtoList.ElementAtOrDefault(2),
                StartsEnd = dtoList.ElementAtOrDefault(3)
            };

            return View(model);
        }
    }



    public class ComesFromMain
    {
        public ExternalConstantDto? Start { get; set; }
        public ExternalConstantDto? Mid { get; set; }
        public ExternalConstantDto? End { get; set; }
        public ExternalConstantDto? StartsEnd { get; set; }
    }
}
