using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using App.Core.Interfaces.Services.ContentManagement;
using App.Core.DTOs.ContentManagement;

namespace App.RazorPages.Pages.Admin.HeroSlider;

public class CreateModel : PageModel
{
    private readonly IHeroSliderService _heroSliderService;

    public CreateModel(IHeroSliderService heroSliderService)
    {
        _heroSliderService = heroSliderService;
    }

    [BindProperty]
    public CreateHeroSliderDto HeroSlider { get; set; } = new();

    public void OnGet()
    {
        // Set default values
        HeroSlider.IsActive = true;
        HeroSlider.DisplayOrder = 1;
        HeroSlider.StartDate = DateTime.Now;
        HeroSlider.EndDate = DateTime.Now.AddDays(90);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var result = await _heroSliderService.CreateAsync(HeroSlider);
            
            if (result.isSuccess)
            {
                TempData["SuccessMessage"] = "Hero Slider başarıyla oluşturuldu.";
                return RedirectToPage("/Admin/HeroSlider/Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return Page();
            }
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, "Bir hata oluştu: " + ex.Message);
            return Page();
        }
    }
}
