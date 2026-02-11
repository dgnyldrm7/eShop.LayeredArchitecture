using App.Core.DTOs.User;
using App.Core.DTOs.UserCoupon;
using App.Core.Entities.OrderManagment;
using App.Core.Entities.ReturnManagment;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.ReturnRequestManagment;
using App.Core.Interfaces.Services.UserManagement;
using App.Infrastructure.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace App.RazorPages.Pages.User
{
    [Authorize]
    [ValidateAntiForgeryToken] // Applied at class level
    public class AccountModel : PageModel
    {   
        private readonly IAuthService _authService;
        private readonly IAddressService _addressService;
        private readonly ICouponService _couponService;
        private readonly IOrderService _orderService;
        private readonly UserManager<AppUser> _userManager;
        private readonly UserService userService;
        private readonly IReturnRequestService returnRequestService;

        public AccountModel(IAuthService authService, IAddressService addressService, ICouponService couponService, UserManager<AppUser> userManager, IOrderService orderService, IReturnRequestService returnRequestService, UserService userService)
        {
            _authService = authService;
            _addressService = addressService;
            _couponService = couponService;
            _userManager = userManager;
            _orderService = orderService;
            this.returnRequestService = returnRequestService;
            this.userService = userService;
        }

        public UserProfileDto? UserProfile { get; set; }

        //Siparişleri burada tutacağız!
        public List<Order> Orders { get; set; } = new();

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }




        //İade İşlemleri için gerekli alan!
        [BindProperty]
        public int OrderItemId { get; set; }

        [BindProperty]
        public string Reason { get; set; } = string.Empty;

        [BindProperty]
        public string? AdditionalNote { get; set; }

        public async Task<IActionResult> OnPostCreateReturnAsync()
        {
            var user = await userService.GetCurrentUserAsync();

            try
            {
                await returnRequestService.AddReturnRequestAsync(new ReturnRequest
                {
                    OrderItemId = OrderItemId,
                    UserId = user!.Id!,
                    Reason = Reason,
                    AdminNote = AdditionalNote
                });

                TempData["SuccessMessage"] = "İade talebiniz başarıyla oluşturuldu.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message; // "Bu sipariş kalemi için zaten bir iade talebi mevcut."
            }

            return RedirectToPage();
        }


        public async Task<IActionResult> OnGetAsync()
        {
            if (User.Identity?.Name == null) return RedirectToPage("/User/Login");

            var result = await _authService.GetUserProfileAsync(User.Identity.Name);

            if (result.isSuccess)
            {
                UserProfile = result.Data;

                Orders = await _orderService.GetOrdersByUserIdAsync(result.Data!.Id);
            }
            else
            {
                ErrorMessage = result.Message;
                Orders = new List<Order>(); // Hatalı durumlarda boş liste dön
            }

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

        public async Task<IActionResult> OnGetCouponsAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { isSuccess = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user == null) return new JsonResult(new { isSuccess = false, message = "Kullanıcı bulunamadı" }) { StatusCode = 404 };
                
                System.Diagnostics.Debug.WriteLine($"DEBUG: User ID: {user.Id}");
                var allCoupons = await _couponService.GetUserCouponsAsync(user.Id);
                System.Diagnostics.Debug.WriteLine($"DEBUG: Found {allCoupons.Count} coupons");
                  var userCouponListDto = new UserCouponListDto
                {                    ValidCoupons = allCoupons.Where(uc => uc.Coupon != null && !uc.IsUsed && uc.Coupon.IsActive && 
                                                    DateTime.UtcNow >= uc.Coupon.StartDate && DateTime.UtcNow <= uc.Coupon.EndDate)
                                           .Select(uc => {
                                               var dto = new UserCouponDto
                                               {
                                                   Id = uc.Id,
                                                   UserId = uc.UserId ?? "",
                                                   CouponId = uc.CouponId,
                                                   IsUsed = uc.IsUsed,
                                                   CreatedAt = uc.AssignedDate,
                                                   UsedAt = uc.UsedDate,
                                                   Coupon = new CouponInfo
                                                   {
                                                       Code = uc.Coupon!.Code ?? "",
                                                       Title = uc.Coupon.Title ?? uc.Coupon.Code ?? "",
                                                       Description = uc.Coupon.Description ?? "",
                                                       DiscountValue = uc.Coupon.DiscountAmount,
                                                       DiscountType = uc.Coupon.DiscountType ?? "Amount",
                                                       StartDate = uc.Coupon.StartDate,
                                                       EndDate = uc.Coupon.EndDate,
                                                       IsActive = uc.Coupon.IsActive,
                                                       UsageLimit = uc.Coupon.UsageLimit,
                                                       UsedCount = uc.Coupon.UsedCount,
                                                       MinimumOrderAmount = uc.Coupon.MinimumOrderAmount
                                                   }
                                               };
                                               dto.CalculateComputedProperties();
                                               return dto;
                                           }).ToList(),                      UsedCoupons = allCoupons.Where(uc => uc.Coupon != null && uc.IsUsed)
                                          .Select(uc => {
                                              var dto = new UserCouponDto
                                              {
                                                  Id = uc.Id,
                                                  UserId = uc.UserId ?? "",
                                                  CouponId = uc.CouponId,
                                                  IsUsed = uc.IsUsed,
                                                  CreatedAt = uc.AssignedDate,
                                                  UsedAt = uc.UsedDate,
                                                  Coupon = new CouponInfo
                                                  {
                                                      Code = uc.Coupon!.Code ?? "",
                                                      Title = uc.Coupon.Title ?? uc.Coupon.Code ?? "",
                                                      Description = uc.Coupon.Description ?? "",
                                                      DiscountValue = uc.Coupon.DiscountAmount,
                                                      DiscountType = uc.Coupon.DiscountType ?? "Amount",
                                                      StartDate = uc.Coupon.StartDate,
                                                      EndDate = uc.Coupon.EndDate,
                                                      IsActive = uc.Coupon.IsActive,
                                                      UsageLimit = uc.Coupon.UsageLimit,
                                                      UsedCount = uc.Coupon.UsedCount,
                                                      MinimumOrderAmount = uc.Coupon.MinimumOrderAmount
                                                  }
                                              };
                                              dto.CalculateComputedProperties();
                                              return dto;
                                          }).ToList(),                      ExpiredCoupons = allCoupons.Where(uc => uc.Coupon != null && !uc.IsUsed && 
                                                      (DateTime.UtcNow > uc.Coupon.EndDate || !uc.Coupon.IsActive))
                                             .Select(uc => {
                                                 var dto = new UserCouponDto
                                                 {
                                                     Id = uc.Id,
                                                     UserId = uc.UserId ?? "",
                                                     CouponId = uc.CouponId,
                                                     IsUsed = uc.IsUsed,
                                                     CreatedAt = uc.AssignedDate,
                                                     UsedAt = uc.UsedDate,
                                                     Coupon = new CouponInfo
                                                     {
                                                         Code = uc.Coupon!.Code ?? "",
                                                         Title = uc.Coupon.Title ?? uc.Coupon.Code ?? "",
                                                         Description = uc.Coupon.Description ?? "",
                                                         DiscountValue = uc.Coupon.DiscountAmount,
                                                         DiscountType = uc.Coupon.DiscountType ?? "Amount",
                                                         StartDate = uc.Coupon.StartDate,
                                                         EndDate = uc.Coupon.EndDate,
                                                         IsActive = uc.Coupon.IsActive,
                                                         UsageLimit = uc.Coupon.UsageLimit,
                                                         UsedCount = uc.Coupon.UsedCount,
                                                         MinimumOrderAmount = uc.Coupon.MinimumOrderAmount
                                                     }
                                                 };
                                                 dto.CalculateComputedProperties();
                                                 return dto;
                                             }).ToList()
                };                return new JsonResult(new { isSuccess = true, message = "Kuponlar başarıyla getirildi", data = userCouponListDto });
            }
            catch (Exception ex) 
            { 
                System.Diagnostics.Debug.WriteLine($"DEBUG ERROR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"DEBUG STACK: {ex.StackTrace}");
                return new JsonResult(new { isSuccess = false, message = "Sunucu hatası: " + ex.Message, stackTrace = ex.StackTrace }) { StatusCode = 500 }; 
            }
        }

        public async Task<IActionResult> OnPostUseCouponAsync()
        {
            try
            {
                if (User.Identity?.Name == null) return new JsonResult(new { isSuccess = false, message = "Kullanıcı oturumu bulunamadı" }) { StatusCode = 401 };
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                if (user == null) return new JsonResult(new { isSuccess = false, message = "Kullanıcı bulunamadı" }) { StatusCode = 404 };
                
                Request.EnableBuffering();
                string jsonContent; 
                using (var reader = new StreamReader(Request.Body, leaveOpen: true)) 
                { 
                    jsonContent = await reader.ReadToEndAsync(); 
                    Request.Body.Position = 0; 
                }
                
                if (string.IsNullOrWhiteSpace(jsonContent)) 
                    return new JsonResult(new { isSuccess = false, message = "Boş istek verisi" }) { StatusCode = 400 };
                
                var requestData = JsonSerializer.Deserialize<JsonElement>(jsonContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (!requestData.TryGetProperty("couponCode", out JsonElement codeElement) || string.IsNullOrEmpty(codeElement.GetString()))
                    return new JsonResult(new { isSuccess = false, message = "Kupon kodu gerekli" }) { StatusCode = 400 };
                
                string couponCode = codeElement.GetString()!;
                var result = await _couponService.UseCouponAsync(couponCode);
                
                return new JsonResult(new { isSuccess = result.isSuccess, message = result.Message });
            }
            catch (Exception ex) 
            { 
                return new JsonResult(new { isSuccess = false, message = "Sunucu hatası: " + ex.Message }) { StatusCode = 500 }; 
            }
        }
    }
}
