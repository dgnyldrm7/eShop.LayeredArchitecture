using App.Core.DTOs.User;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace App.RazorPages.Pages.User
{
    [Authorize]
    [ValidateAntiForgeryToken] // Applied at class level
    public class AccountModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly IAddressService _addressService;
        private readonly UserManager<AppUser> _userManager;

        public AccountModel(IAuthService authService, IAddressService addressService, UserManager<AppUser> userManager)
        {
            _authService = authService;
            _addressService = addressService;
            _userManager = userManager;
        }

        public UserProfileDto? UserProfile { get; set; }
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (User.Identity?.Name == null) return RedirectToPage("/User/Login");
            var result = await _authService.GetUserProfileAsync(User.Identity.Name);
            if (result.isSuccess) UserProfile = result.Data;
            else ErrorMessage = result.Message;
            return Page();
        }

        public async Task<IActionResult> OnPostUpdateProfileAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { success = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                Request.EnableBuffering();
                string jsonContent; using (var reader = new StreamReader(Request.Body, leaveOpen: true)) { jsonContent = await reader.ReadToEndAsync(); Request.Body.Position = 0; }
                if (string.IsNullOrWhiteSpace(jsonContent)) return new JsonResult(new { success = false, message = "Boş istek verisi" }) { StatusCode = 400 };
                UserProfileDto? profileDto = JsonSerializer.Deserialize<UserProfileDto>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (profileDto == null) return new JsonResult(new { success = false, message = "Profil verisi eksik" }) { StatusCode = 400 };
                var result = await _authService.UpdateUserProfileAsync(User.Identity.Name, profileDto);
                return new JsonResult(new { success = result.isSuccess, message = result.Message });
            }
            catch (Exception ex) { return new JsonResult(new { success = false, message = "Sunucu hatası: " + ex.Message }) { StatusCode = 500 }; }
        }

        public async Task<IActionResult> OnPostChangePasswordAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { success = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                Request.EnableBuffering();
                string jsonContent; using (var reader = new StreamReader(Request.Body, leaveOpen: true)) { jsonContent = await reader.ReadToEndAsync(); Request.Body.Position = 0; }
                if (string.IsNullOrWhiteSpace(jsonContent)) return new JsonResult(new { success = false, message = "Boş istek verisi" }) { StatusCode = 400 };
                ChangePasswordDto? dto = JsonSerializer.Deserialize<ChangePasswordDto>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (dto == null) return new JsonResult(new { success = false, message = "Şifre verisi eksik" }) { StatusCode = 400 };
                var result = await _authService.ChangePasswordAsync(User.Identity.Name, dto.CurrentPassword, dto.NewPassword);
                return new JsonResult(new { success = result.isSuccess, message = result.Message });
            }
            catch (Exception ex) { return new JsonResult(new { success = false, message = "Sunucu hatası: " + ex.Message }) { StatusCode = 500 }; }
        }

        public async Task<IActionResult> OnGetAddressesAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { success = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user == null) return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı" }) { StatusCode = 404 };
                var result = await _addressService.GetUserAddressesAsync(user.Id);
                return new JsonResult(new { success = result.isSuccess, message = result.Message, data = result.Data });
            }
            catch (Exception ex) { return new JsonResult(new { success = false, message = "Sunucu hatası: " + ex.Message }) { StatusCode = 500 }; }
        }

        public async Task<IActionResult> OnPostAddAddressAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { success = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user == null) return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı" }) { StatusCode = 404 };
                Request.EnableBuffering();
                string jsonContent; using (var reader = new StreamReader(Request.Body, leaveOpen: true)) { jsonContent = await reader.ReadToEndAsync(); Request.Body.Position = 0; }
                if (string.IsNullOrWhiteSpace(jsonContent)) return new JsonResult(new { success = false, message = "Boş istek verisi" }) { StatusCode = 400 };
                CreateAddressDto? createDto = JsonSerializer.Deserialize<CreateAddressDto>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (createDto == null) return new JsonResult(new { success = false, message = "Adres verisi eksik" }) { StatusCode = 400 };
                var result = await _addressService.AddAddressAsync(user.Id, createDto);
                return new JsonResult(new { success = result.isSuccess, message = result.Message, data = result.Data });
            }
            catch (Exception ex) { return new JsonResult(new { success = false, message = "Sunucu hatası: " + ex.Message }) { StatusCode = 500 }; }
        }

        public async Task<IActionResult> OnPostUpdateAddressAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { success = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user == null) return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı" }) { StatusCode = 404 };

                Request.EnableBuffering();
                string jsonContent; using (var reader = new StreamReader(Request.Body, leaveOpen: true)) { jsonContent = await reader.ReadToEndAsync(); Request.Body.Position = 0; }
                if (string.IsNullOrWhiteSpace(jsonContent)) return new JsonResult(new { success = false, message = "Boş istek verisi" }) { StatusCode = 400 };

                JsonElement requestData = JsonSerializer.Deserialize<JsonElement>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (!requestData.TryGetProperty("id", out JsonElement idElement) || !idElement.TryGetInt32(out int addressId))
                    return new JsonResult(new { success = false, message = "Adres ID'si gerekli veya geçersiz formatta" }) { StatusCode = 400 };

                CreateAddressDto? updateDto = JsonSerializer.Deserialize<CreateAddressDto>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (updateDto == null) return new JsonResult(new { success = false, message = "Adres verisi eksik" }) { StatusCode = 400 };
                
                var result = await _addressService.UpdateAddressAsync(addressId, user.Id, updateDto);
                return new JsonResult(new { success = result.isSuccess, message = result.Message, data = result.Data });
            }
            catch (JsonException jsonEx)
            {
                // Log the jsonEx.Message or jsonContent for more details if needed
                return new JsonResult(new { success = false, message = "Geçersiz JSON formatı: " + jsonEx.Message }) { StatusCode = 400 };
            }
            catch (Exception ex)
            {
                // Log ex.Message for more details
                return new JsonResult(new { success = false, message = "Sunucu hatası: " + ex.Message }) { StatusCode = 500 };
            }
        }

        public async Task<IActionResult> OnPostDeleteAddressAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { success = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user == null) return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı" }) { StatusCode = 404 };
                Request.EnableBuffering();
                string jsonContent; using (var reader = new StreamReader(Request.Body, leaveOpen: true)) { jsonContent = await reader.ReadToEndAsync(); Request.Body.Position = 0; }
                if (string.IsNullOrWhiteSpace(jsonContent)) return new JsonResult(new { success = false, message = "Boş istek verisi" }) { StatusCode = 400 };
                var requestData = JsonSerializer.Deserialize<JsonElement>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (!requestData.TryGetProperty("addressId", out JsonElement idElement) || !idElement.TryGetInt32(out int addressId))
                    return new JsonResult(new { success = false, message = "Adres ID'si gerekli" }) { StatusCode = 400 };
                var result = await _addressService.DeleteAddressAsync(addressId, user.Id);
                return new JsonResult(new { success = result.isSuccess, message = result.Message });
            }
            catch (Exception ex) { return new JsonResult(new { success = false, message = "Sunucu hatası: " + ex.Message }) { StatusCode = 500 }; }
        }

        public async Task<IActionResult> OnPostSetDefaultAddressAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { success = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user == null) return new JsonResult(new { success = false, message = "Kullanıcı bulunamadı" }) { StatusCode = 404 };
                Request.EnableBuffering();
                string jsonContent; using (var reader = new StreamReader(Request.Body, leaveOpen: true)) { jsonContent = await reader.ReadToEndAsync(); Request.Body.Position = 0; }
                if (string.IsNullOrWhiteSpace(jsonContent)) return new JsonResult(new { success = false, message = "Boş istek verisi" }) { StatusCode = 400 };
                var requestData = JsonSerializer.Deserialize<JsonElement>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (!requestData.TryGetProperty("addressId", out JsonElement idElement) || !idElement.TryGetInt32(out int addressId))
                    return new JsonResult(new { success = false, message = "Adres ID'si gerekli" }) { StatusCode = 400 };
                var result = await _addressService.SetDefaultAddressAsync(addressId, user.Id);
                return new JsonResult(new { success = result.isSuccess, message = result.Message });
            }
            catch (Exception ex) { return new JsonResult(new { success = false, message = "Sunucu hatası: " + ex.Message }) { StatusCode = 500 }; }
        }
    }
}
