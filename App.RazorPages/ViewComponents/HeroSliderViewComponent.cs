using Microsoft.AspNetCore.Mvc;
using App.Core.Interfaces.Services.ContentManagement;
using App.Core.DTOs.ContentManagement;

namespace App.RazorPages.ViewComponents;

public class HeroSliderViewComponent : ViewComponent
{
    private readonly IHeroSliderService _heroSliderService;

    public HeroSliderViewComponent(IHeroSliderService heroSliderService)
    {
        _heroSliderService = heroSliderService;    }

    public class HeroSliderViewModel
    {
        public List<HeroSliderDto> Slides { get; set; } = new();
        public int AutoSlideInterval { get; set; } = 5000; // 5 seconds
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var result = await _heroSliderService.GetActiveAsync();
        
        var model = new HeroSliderViewModel
        {
            Slides = result.isSuccess ? result.Data?.ToList() ?? new List<HeroSliderDto>() : new List<HeroSliderDto>(),
            AutoSlideInterval = 6000
        };

        return View(model);
    }
}