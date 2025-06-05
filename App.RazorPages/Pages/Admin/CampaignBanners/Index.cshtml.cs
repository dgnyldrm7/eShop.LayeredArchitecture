using App.Core.Entities.ContentManagement;
using App.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin.CampaignBanners
{
    public class IndexModel : PageModel
    {
        private readonly ICampaignBannerService _campaignBannerService;

        public IndexModel(ICampaignBannerService campaignBannerService)
        {
            _campaignBannerService = campaignBannerService;
        }

        public List<CampaignBanner> CampaignBanners { get; set; } = new();

        public async Task OnGetAsync()
        {
            var campaignBanners = await _campaignBannerService.GetAllCampaignBannersAsync();
            CampaignBanners = campaignBanners?.ToList() ?? new List<CampaignBanner>();
        }        public async Task<IActionResult> OnPostCreateAsync()
        {
            try
            {
                // Form verilerini güvenli bir şekilde al
                var title = Request.Form["title"].ToString();
                var subtitle = Request.Form["subtitle"].ToString();
                var discountText = Request.Form["discountText"].ToString();
                var endDateStr = Request.Form["endDate"].ToString();
                var imageUrl = Request.Form["imageUrl"].ToString();
                var buttonText = Request.Form["buttonText"].ToString();
                var buttonLink = Request.Form["buttonLink"].ToString();
                var textColor = Request.Form["textColor"].ToString();
                var backgroundColor = Request.Form["backgroundColor"].ToString();
                var displayOrderStr = Request.Form["displayOrder"].ToString();
                var isActiveStr = Request.Form["isActive"].ToString();

                // Validation
                if (string.IsNullOrWhiteSpace(title))
                {
                    return new JsonResult(new { success = false, message = "Başlık gereklidir", errors = new { title = new[] { "Başlık gereklidir" } } });
                }

                if (string.IsNullOrWhiteSpace(subtitle))
                {
                    return new JsonResult(new { success = false, message = "Alt başlık gereklidir", errors = new { subtitle = new[] { "Alt başlık gereklidir" } } });
                }

                if (string.IsNullOrWhiteSpace(discountText))
                {
                    return new JsonResult(new { success = false, message = "İndirim metni gereklidir", errors = new { discountText = new[] { "İndirim metni gereklidir" } } });
                }

                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    return new JsonResult(new { success = false, message = "Resim URL'si gereklidir", errors = new { imageUrl = new[] { "Resim URL'si gereklidir" } } });
                }

                if (!DateTime.TryParse(endDateStr, out var endDate) || endDate <= DateTime.Now)
                {
                    return new JsonResult(new { success = false, message = "Bitiş tarihi gelecek bir tarih olmalıdır", errors = new { endDate = new[] { "Bitiş tarihi gelecek bir tarih olmalıdır" } } });
                }

                if (!int.TryParse(displayOrderStr, out var displayOrder))
                {
                    displayOrder = 0;
                }                var campaignBanner = new CampaignBanner
                {
                    Title = title,
                    Subtitle = subtitle,
                    DiscountText = discountText,
                    EndDate = endDate,
                    ImageUrl = imageUrl,
                    ButtonText = string.IsNullOrWhiteSpace(buttonText) ? "SHOP NOW" : buttonText,
                    ButtonLink = string.IsNullOrWhiteSpace(buttonLink) ? "#" : buttonLink,
                    TextColor = string.IsNullOrWhiteSpace(textColor) ? "#333333" : textColor,
                    BackgroundColor = string.IsNullOrWhiteSpace(backgroundColor) ? "#ffffff" : backgroundColor,
                    DisplayOrder = displayOrder,
                    IsActive = isActiveStr == "true" || isActiveStr == "on"
                };

                var createdBanner = await _campaignBannerService.CreateCampaignBannerAsync(campaignBanner);
                return new JsonResult(new { success = true, message = "Kampanya banner'ı başarıyla oluşturuldu" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }        public async Task<IActionResult> OnPostUpdateAsync()
        {
            try
            {
                // Form verilerini güvenli bir şekilde al
                var idStr = Request.Form["id"].ToString();
                var title = Request.Form["title"].ToString();
                var subtitle = Request.Form["subtitle"].ToString();
                var discountText = Request.Form["discountText"].ToString();
                var endDateStr = Request.Form["endDate"].ToString();
                var imageUrl = Request.Form["imageUrl"].ToString();
                var buttonText = Request.Form["buttonText"].ToString();
                var buttonLink = Request.Form["buttonLink"].ToString();
                var textColor = Request.Form["textColor"].ToString();
                var backgroundColor = Request.Form["backgroundColor"].ToString();
                var displayOrderStr = Request.Form["displayOrder"].ToString();
                var isActiveStr = Request.Form["isActive"].ToString();

                if (!int.TryParse(idStr, out var id) || id <= 0)
                {
                    return new JsonResult(new { success = false, message = "Geçersiz ID" });
                }

                // Validation
                if (string.IsNullOrWhiteSpace(title))
                {
                    return new JsonResult(new { success = false, message = "Başlık gereklidir", errors = new { title = new[] { "Başlık gereklidir" } } });
                }

                if (string.IsNullOrWhiteSpace(subtitle))
                {
                    return new JsonResult(new { success = false, message = "Alt başlık gereklidir", errors = new { subtitle = new[] { "Alt başlık gereklidir" } } });
                }

                if (string.IsNullOrWhiteSpace(discountText))
                {
                    return new JsonResult(new { success = false, message = "İndirim metni gereklidir", errors = new { discountText = new[] { "İndirim metni gereklidir" } } });
                }

                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    return new JsonResult(new { success = false, message = "Resim URL'si gereklidir", errors = new { imageUrl = new[] { "Resim URL'si gereklidir" } } });
                }

                if (!DateTime.TryParse(endDateStr, out var endDate) || endDate <= DateTime.Now)
                {
                    return new JsonResult(new { success = false, message = "Bitiş tarihi gelecek bir tarih olmalıdır", errors = new { endDate = new[] { "Bitiş tarihi gelecek bir tarih olmalıdır" } } });
                }

                if (!int.TryParse(displayOrderStr, out var displayOrder))
                {
                    displayOrder = 0;
                }                var campaignBanner = new CampaignBanner
                {
                    Id = id,
                    Title = title,
                    Subtitle = subtitle,
                    DiscountText = discountText,
                    EndDate = endDate,
                    ImageUrl = imageUrl,
                    ButtonText = string.IsNullOrWhiteSpace(buttonText) ? "SHOP NOW" : buttonText,
                    ButtonLink = string.IsNullOrWhiteSpace(buttonLink) ? "#" : buttonLink,
                    TextColor = string.IsNullOrWhiteSpace(textColor) ? "#333333" : textColor,
                    BackgroundColor = string.IsNullOrWhiteSpace(backgroundColor) ? "#ffffff" : backgroundColor,
                    DisplayOrder = displayOrder,
                    IsActive = isActiveStr == "true" || isActiveStr == "on"
                };

                await _campaignBannerService.UpdateCampaignBannerAsync(campaignBanner);
                return new JsonResult(new { success = true, message = "Kampanya banner'ı başarıyla güncellendi" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }        public async Task<IActionResult> OnPostDeleteAsync()
        {
            try
            {
                var idStr = Request.Form["id"].ToString();
                
                if (!int.TryParse(idStr, out var id) || id <= 0)
                {
                    return new JsonResult(new { success = false, message = "Geçersiz ID" });
                }

                await _campaignBannerService.DeleteCampaignBannerAsync(id);
                return new JsonResult(new { success = true, message = "Kampanya banner'ı başarıyla silindi" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }        public async Task<IActionResult> OnPostToggleStatusAsync()
        {
            try
            {
                var idStr = Request.Form["id"].ToString();
                
                if (!int.TryParse(idStr, out var id) || id <= 0)
                {
                    return new JsonResult(new { success = false, message = "Geçersiz ID" });
                }

                var banner = await _campaignBannerService.GetCampaignBannerByIdAsync(id);
                if (banner == null)
                {
                    return new JsonResult(new { success = false, message = "Banner bulunamadı" });
                }

                banner.IsActive = !banner.IsActive;
                await _campaignBannerService.UpdateCampaignBannerAsync(banner);

                return new JsonResult(new { success = true, message = $"Banner {(banner.IsActive ? "aktif" : "pasif")} edildi" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }
    }
}
