using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using App.Core.Interfaces.Services.ContentManagement;
using App.Core.DTOs.ContentManagement;
using System.Text.Json;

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
    }    public async Task<IActionResult> OnPostToggleStatusAsync(int id)
    {
        try
        {
            var getResult = await _heroSliderService.GetByIdAsync(id);
            if (!getResult.isSuccess || getResult.Data == null)
            {
                return new JsonResult(new { success = false, message = "Hero Slider bulunamadı." });
            }

            var slider = getResult.Data;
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
                return new JsonResult(new { 
                    success = true, 
                    message = $"Hero Slider durumu başarıyla {(updateDto.IsActive ? "aktif" : "pasif")} yapıldı." 
                });
            }
            else
            {
                return new JsonResult(new { success = false, message = result.Message });
            }
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = "Bir hata oluştu: " + ex.Message });
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _heroSliderService.DeleteAsync(id);
            
            if (result.isSuccess)
            {
                return new JsonResult(new { success = true, message = "Hero Slider başarıyla silindi." });
            }
            else
            {
                return new JsonResult(new { success = false, message = result.Message });
            }
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = "Bir hata oluştu: " + ex.Message });
        }
    }

    public async Task<IActionResult> OnGetGetByIdAsync(int id)
    {
        try
        {
            var result = await _heroSliderService.GetByIdAsync(id);
            
            if (result.isSuccess && result.Data != null)
            {
                return new JsonResult(new { success = true, data = result.Data });
            }
            else
            {
                return new JsonResult(new { success = false, message = "Hero Slider bulunamadı." });
            }
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = "Bir hata oluştu: " + ex.Message });
        }
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        try
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();
            var createDto = JsonSerializer.Deserialize<CreateHeroSliderDto>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (createDto == null)
            {
                return new JsonResult(new { success = false, message = "Geçersiz veri." });
            }

            var result = await _heroSliderService.CreateAsync(createDto);
            
            if (result.isSuccess)
            {
                return new JsonResult(new { success = true, message = "Hero Slider başarıyla oluşturuldu." });
            }
            else
            {
                return new JsonResult(new { success = false, message = result.Message });
            }
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = "Bir hata oluştu: " + ex.Message });
        }
    }

    public async Task<IActionResult> OnPostUpdateAsync()
    {
        try
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();
            var updateDto = JsonSerializer.Deserialize<UpdateHeroSliderDto>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (updateDto == null)
            {
                return new JsonResult(new { success = false, message = "Geçersiz veri." });
            }

            var result = await _heroSliderService.UpdateAsync(updateDto);
            
            if (result.isSuccess)
            {
                return new JsonResult(new { success = true, message = "Hero Slider başarıyla güncellendi." });
            }
            else
            {
                return new JsonResult(new { success = false, message = result.Message });
            }
        }
        catch (Exception ex)
        {
            return new JsonResult(new { success = false, message = "Bir hata oluştu: " + ex.Message });
        }
    }
}
