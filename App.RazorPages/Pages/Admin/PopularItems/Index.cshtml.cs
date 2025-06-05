using App.Core.Entities.ContentManagement;
using App.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace App.RazorPages.Pages.Admin.PopularItems
{
    public class IndexModel : PageModel
    {
        private readonly IPopularItemService _popularItemService;

        public IndexModel(IPopularItemService popularItemService)
        {
            _popularItemService = popularItemService;
        }

        public List<PopularItem> PopularItems { get; set; } = new();        public async Task OnGetAsync()
        {
            var result = await _popularItemService.GetAllPopularItemsAsync();
            if (result.isSuccess && result.Data != null)
            {
                PopularItems = result.Data.ToList();
            }
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            try
            {
                var requestBody = await new StreamReader(Request.Body).ReadToEndAsync();
                var popularItem = JsonSerializer.Deserialize<PopularItem>(requestBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (popularItem == null)
                {
                    return new JsonResult(new { success = false, message = "Geçersiz veri" });
                }

                // Validation
                if (string.IsNullOrWhiteSpace(popularItem.Name))
                {
                    return new JsonResult(new { success = false, message = "Ürün adı gereklidir", errors = new { name = new[] { "Ürün adı gereklidir" } } });
                }

                if (string.IsNullOrWhiteSpace(popularItem.ImageUrl))
                {
                    return new JsonResult(new { success = false, message = "Resim URL'si gereklidir", errors = new { imageUrl = new[] { "Resim URL'si gereklidir" } } });
                }

                if (popularItem.DisplayOrder <= 0)
                {
                    return new JsonResult(new { success = false, message = "Görüntüleme sırası 1'den büyük olmalıdır", errors = new { displayOrder = new[] { "Görüntüleme sırası 1'den büyük olmalıdır" } } });
                }                var result = await _popularItemService.CreatePopularItemAsync(popularItem);

                if (result.isSuccess)
                {
                    return new JsonResult(new { success = true, message = "Popüler ürün başarıyla oluşturuldu" });
                }
                else
                {
                    return new JsonResult(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            try
            {
                var requestBody = await new StreamReader(Request.Body).ReadToEndAsync();
                var popularItem = JsonSerializer.Deserialize<PopularItem>(requestBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (popularItem == null || popularItem.Id <= 0)
                {
                    return new JsonResult(new { success = false, message = "Geçersiz veri" });
                }

                // Validation
                if (string.IsNullOrWhiteSpace(popularItem.Name))
                {
                    return new JsonResult(new { success = false, message = "Ürün adı gereklidir", errors = new { name = new[] { "Ürün adı gereklidir" } } });
                }

                if (string.IsNullOrWhiteSpace(popularItem.ImageUrl))
                {
                    return new JsonResult(new { success = false, message = "Resim URL'si gereklidir", errors = new { imageUrl = new[] { "Resim URL'si gereklidir" } } });
                }

                if (popularItem.DisplayOrder <= 0)
                {
                    return new JsonResult(new { success = false, message = "Görüntüleme sırası 1'den büyük olmalıdır", errors = new { displayOrder = new[] { "Görüntüleme sırası 1'den büyük olmalıdır" } } });
                }                var result = await _popularItemService.UpdatePopularItemAsync(popularItem);

                if (result.isSuccess)
                {
                    return new JsonResult(new { success = true, message = "Popüler ürün başarıyla güncellendi" });
                }
                else
                {
                    return new JsonResult(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync()
        {
            try
            {
                var requestBody = await new StreamReader(Request.Body).ReadToEndAsync();
                var data = JsonSerializer.Deserialize<JsonElement>(requestBody);
                
                if (!data.TryGetProperty("id", out var idElement) || !idElement.TryGetInt32(out var id))
                {
                    return new JsonResult(new { success = false, message = "Geçersiz ID" });
                }                var result = await _popularItemService.DeletePopularItemAsync(id);

                if (result.isSuccess)
                {
                    return new JsonResult(new { success = true, message = "Popüler ürün başarıyla silindi" });
                }
                else
                {
                    return new JsonResult(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }

        public async Task<IActionResult> OnPostToggleStatusAsync()
        {
            try
            {
                var requestBody = await new StreamReader(Request.Body).ReadToEndAsync();
                var data = JsonSerializer.Deserialize<JsonElement>(requestBody);
                
                if (!data.TryGetProperty("id", out var idElement) || !idElement.TryGetInt32(out var id))
                {
                    return new JsonResult(new { success = false, message = "Geçersiz ID" });
                }                var result = await _popularItemService.TogglePopularItemStatusAsync(id);

                if (result.isSuccess)
                {
                    return new JsonResult(new { success = true, message = result.Message });
                }
                else
                {
                    return new JsonResult(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = $"Bir hata oluştu: {ex.Message}" });
            }
        }
    }
}
