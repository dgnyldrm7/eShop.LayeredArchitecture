using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using App.Core.Interfaces.Services.ContentManagement;
using App.Core.DTOs.ContentManagement;

namespace App.RazorPages.Pages.Admin.HeroSlider;

public class IndexModel : PageModel
{
    private readonly IHeroSliderService _heroSliderService;

    public IndexModel(IHeroSliderService heroSliderService)
    {
        _heroSliderService = heroSliderService;
    }

    public List<HeroSliderDto> HeroSliders { get; set; } = new();

    public async Task OnGetAsync()
    {
        var result = await _heroSliderService.GetAllAsync();
        if (result.isSuccess && result.Data != null)
        {
            HeroSliders = result.Data.OrderBy(x => x.DisplayOrder).ToList();
        }
    }

    public async Task<IActionResult> OnPostToggleStatusAsync(int id)
    {
        try
        {
            var getResult = await _heroSliderService.GetByIdAsync(id);
            if (!getResult.isSuccess || getResult.Data == null)
            {
                TempData["ErrorMessage"] = "Hero Slider bulunamadı.";
                return RedirectToPage();
            }            var slider = getResult.Data;
            var updateDto = new UpdateHeroSliderDto
            {
                Id = id,
                Title = slider.Title,
                Subtitle = slider.Subtitle,
                ImageUrl = slider.ImageUrl,
                ButtonText = slider.ButtonText,
                ButtonUrl = slider.ButtonUrl,
                DisplayOrder = slider.DisplayOrder,
                IsActive = !slider.IsActive, // Toggle status
                StartDate = slider.StartDate,
                EndDate = slider.EndDate
            };

            var result = await _heroSliderService.UpdateAsync(updateDto);
            
            if (result.isSuccess)
            {
                TempData["SuccessMessage"] = $"Hero Slider durumu başarıyla {(updateDto.IsActive ? "aktif" : "pasif")} yapıldı.";
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Bir hata oluştu: " + ex.Message;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _heroSliderService.DeleteAsync(id);
            
            if (result.isSuccess)
            {
                TempData["SuccessMessage"] = "Hero Slider başarıyla silindi.";
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = "Bir hata oluştu: " + ex.Message;
        }

        return RedirectToPage();
    }
}
