using App.RazorPages.Viewmodels;
using Microsoft.AspNetCore.Mvc;
using App.Core.Interfaces.Services;

namespace App.RazorPages.ViewComponents
{
    public class PopularItemsViewComponent : ViewComponent
    {
        private readonly IPopularItemService _popularItemService;

        public PopularItemsViewComponent(IPopularItemService popularItemService)
        {
            _popularItemService = popularItemService;
        }

        public async Task<IViewComponentResult> InvokeAsync()        {
            var result = await _popularItemService.GetActivePopularItemsAsync();
            
            var model = new PopularItemsViewModel();
            
            if (result.isSuccess && result.Data != null)
            {
                model.Items = result.Data.Select(item => new PopularItem
                {
                    Id = item.Id,
                    Name = item.Name,
                    ImageUrl = item.ImageUrl,
                    ShopUrl = item.ShopUrl,
                    AosDelay = item.AosDelay
                }).ToList();
            }
            else
            {
                // Fallback to empty list if service call fails
                model.Items = new List<PopularItem>();
            }

            return View(model);
        }
    }
}
