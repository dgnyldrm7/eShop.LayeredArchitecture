using App.Core.DTOs.ContentManagement;
using App.Core.Interfaces.Services.ContentManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin.HeroSlider
{
    public class EditModel : PageModel
    {
        private readonly IHeroSliderService _heroSliderService;

        public EditModel(IHeroSliderService heroSliderService)
        {
            _heroSliderService = heroSliderService;
        }        [BindProperty]
        public UpdateHeroSliderDto HeroSlider { get; set; } = new();        public async Task<IActionResult> OnGetAsync(int id)
        {
            var result = await _heroSliderService.GetByIdAsync(id);
            if (!result.isSuccess || result.Data == null)
            {
                return NotFound();
            }

            var heroSlider = result.Data;
            HeroSlider = new UpdateHeroSliderDto
            {
                Id = heroSlider.Id,
                Title = heroSlider.Title,
                Subtitle = heroSlider.Subtitle,
                ImageUrl = heroSlider.ImageUrl,
                ButtonText = heroSlider.ButtonText,
                ButtonUrl = heroSlider.ButtonUrl,
                DisplayOrder = heroSlider.DisplayOrder,
                IsActive = heroSlider.IsActive,
                StartDate = heroSlider.StartDate,
                EndDate = heroSlider.EndDate
            };

            return Page();
        }        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var result = await _heroSliderService.UpdateAsync(HeroSlider);
                if (result.isSuccess)
                {
                    TempData["SuccessMessage"] = "Hero Slider başarıyla güncellendi.";
                    return RedirectToPage("./Index");
                }
                else
                {
                    ModelState.AddModelError("", result.Message);
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu: " + ex.Message);
                return Page();
            }
        }
    }
}
