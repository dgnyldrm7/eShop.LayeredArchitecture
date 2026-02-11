using App.Core.DTOs.User;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.Email;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Result;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Services.Services.User
{    
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IUnitOfWork unitOfWork;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _env;
        private readonly ICartService _cartService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IUnitOfWork unitOfWork, IEmailService emailService, IWebHostEnvironment env, ICartService cartService, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            this.unitOfWork = unitOfWork;
            _emailService = emailService;
            _env = env;
            _cartService = cartService;
            _httpContextAccessor = httpContextAccessor;
        }/// <summary>
         /// 
         /// Kullanıcı için geniş ölçekli bir login doğrulaması sağlar.
         /// 
         /// </summary>
        public async Task<ServiceResult> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null)
            {
                return ServiceResult.FailResult("Bu kullanıcı bulunamadı.");
            }

            // Hesap kilitli mi?
            if (await _userManager.IsLockedOutAsync(user))
                return ServiceResult.FailResult("Bu kullanıcı banlanmış.");

            // Şifre doğru mu?
            if (await _userManager.CheckPasswordAsync(user, loginDto.Password))
            {
                // Hatalı giriş sayısını sıfırla
                await _userManager.ResetAccessFailedCountAsync(user);

                // Custom claims oluştur
                var claims = new List<System.Security.Claims.Claim>
                {
                    new System.Security.Claims.Claim("FirstName", user.FirstName),
                    new System.Security.Claims.Claim("LastName", user.LastName),
                    new System.Security.Claims.Claim("FullName", $"{user.FirstName} {user.LastName}")
                };

                // Kullanıcının rollerini al ve claim olarak ekle
                var roles = await _userManager.GetRolesAsync(user);
                foreach (var role in roles)
                {
                    claims.Add(new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, role));
                }

                // Eğer kullanıcıya DB’de rol atanmamışsa, default olarak Customer ekle
                if (!roles.Any())
                {
                    claims.Add(new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, "Customer"));
                }

                // Claims ile giriş yaptır
                await _signInManager.SignInWithClaimsAsync(user, isPersistent: loginDto.RememberMe, claims);

                var sessionId = _httpContextAccessor.HttpContext.Request.Cookies["Morlido_Cart_SessionID"];
                
                if (!string.IsNullOrEmpty(sessionId))
                {
                    await _cartService.MergeGuestCartAsync(user.Id, sessionId);
                }

                return ServiceResult.SuccessResult("Sisteme giriş yapıldı", new LoginResponseDto
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email
                });

            }
            else
            {
                // Hatalı giriş sayısını artır
                await _userManager.AccessFailedAsync(user);
                return ServiceResult.FailResult("Hatalı giriş yapıldı.");
            }
        }


        /// <summary>
        /// İlgili yeni müşteri, sisteme kayıt olmak için RegisterDto'yu kullanır.
        /// </summary>
        public async Task<ServiceResult> RegisterAsync(RegisterDto model)
        {
            if (model == null)
                return ServiceResult.FailResult("Kayıt bilgileri boş olamaz.");

            var existingUserMail = await _userManager.FindByEmailAsync(model.Email);

            if (existingUserMail != null)
                return ServiceResult.FailResult("Bu email adresi zaten kayıtlı.");

            var existingUserNumber = await _userManager.Users
                .FirstOrDefaultAsync(x => x.PhoneNumber == model.PhoneNumber);

            if (existingUserNumber != null)
                return ServiceResult.FailResult("Bu numara zaten kayıtlı.");

            var newUser = new AppUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.PhoneNumber,
                CreatedDate = DateTime.UtcNow,
            };

            try
            {
                await unitOfWork.BeginTransactionAsync();

                var result = await _userManager.CreateAsync(newUser, model.Password);

                newUser.IsActive = true;

                newUser.City = "Türkiye";

                if (!result.Succeeded)
                {
                    await unitOfWork.RollbackAsync(CancellationToken.None);
                    return ServiceResult.FailResult(string.Join("; ", result.Errors.Select(e => e.Description)));
                }

                await _userManager.AddToRoleAsync(newUser, "Customer");

                await unitOfWork.SaveChangesAsync();

                await unitOfWork.CommitAsync(CancellationToken.None);

                //Müşteriye hoşgeldin maili gönderelim!
                var path = Path.Combine(_env.WebRootPath, "mail-templates", "newcustomer.html");

                // HTML'İ OKU
                string html = await System.IO.File.ReadAllTextAsync(path);

                // Placeholder değiştir
                html = html.Replace("{{FullName}}", $"{newUser.FirstName} {newUser.LastName}");

                // MAİLİ GÖNDER
                await _emailService.SendWelcomeEmailAsync(newUser.Email, "Morlido'ya Hoşgeldiniz!", html);

                return ServiceResult.SuccessResult("Başarıyla kayıt oluşturuldu.", newUser);

            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackAsync(CancellationToken.None);
                return ServiceResult.FailResult("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }

        public async Task Logout(object response)
        {
            await _signInManager.SignOutAsync();
        }


        /// <summary>
        /// Sistemden çıkış yapmayı sağlar. Ekstra var olan cookiyi de silmeye yarar.
        /// </summary>
        public async Task Logout(HttpResponse response)
        {
            await _signInManager.SignOutAsync();

            var cookieOptions = new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(-1),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None
            };

            response.Cookies.Delete("Morlidocom", cookieOptions);
        }

        /// <summary>
        /// İlgili kullanıcının şifresini değiştirme service'idir.
        /// </summary>
        /// <param name="userEmail"></param>
        /// <param name="currentPassword"></param>
        /// <param name="newPassword"></param>
        /// <returns></returns>
        public async Task<ServiceResult> ChangePasswordAsync(string userEmail, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (!result.Succeeded)
                return ServiceResult.FailResult(string.Join("; ", result.Errors.Select(e => e.Description)));

            await _signInManager.RefreshSignInAsync(user); // cookie güncelle
            return ServiceResult.SuccessResult("Şifre başarıyla değiştirildi.");
        }


        public async Task<ServiceResult> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
                return ServiceResult.FailResult(string.Join("; ", result.Errors.Select(e => e.Description)));

            return ServiceResult.SuccessResult("Email başarıyla onaylandı.");
        }        public async Task<ServiceResult> SendEmailConfirmationAsync(string userEmail, Func<string, string, string> confirmationLinkBuilder)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");
            if (user.EmailConfirmed)
                return ServiceResult.FailResult("Email zaten onaylanmış.");
            if (string.IsNullOrEmpty(user.Email))
                return ServiceResult.FailResult("Kullanıcının email adresi bulunamadı.");

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = confirmationLinkBuilder(user.Id, token);
            
            var emailSent = await _emailService.SendEmailConfirmationAsync(user.Email, confirmationLink);
            if (!emailSent)
                return ServiceResult.FailResult("Email gönderilirken hata oluştu.");
                
            return ServiceResult.SuccessResult("Onay maili gönderildi.");
        }        public async Task<ServiceResult> SendPasswordResetEmailAsync(string userEmail, Func<string, string, string> resetLinkBuilder)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");
            if (string.IsNullOrEmpty(user.Email))
                return ServiceResult.FailResult("Kullanıcının email adresi bulunamadı.");
                
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetLink = resetLinkBuilder(user.Id, token);
            
            var emailSent = await _emailService.SendPasswordResetEmailAsync(user.Email, resetLink);
            if (!emailSent)
                return ServiceResult.FailResult("Email gönderilirken hata oluştu.");
                
            return ServiceResult.SuccessResult("Şifre sıfırlama maili gönderildi.");
        }

        public async Task<ServiceResult> ResetPasswordAsync(string userId, string token, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
            if (!result.Succeeded)
                return ServiceResult.FailResult(string.Join("; ", result.Errors.Select(e => e.Description)));
            return ServiceResult.SuccessResult("Şifre başarıyla sıfırlandı.");
        }        /// <summary>
        /// Kullanıcının profil bilgilerini getirir
        /// </summary>
        public async Task<ServiceResult<UserProfileDto>> GetUserProfileAsync(string userEmail)
        {
            Console.WriteLine($"[AuthService] Getting user profile for email: {userEmail}");
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
            {
                Console.WriteLine($"[AuthService] User not found for email: {userEmail}");
                return ServiceResult<UserProfileDto>.FailResult("Kullanıcı bulunamadı.");
            }

            Console.WriteLine($"[AuthService] User found - ID: {user.Id}, FirstName: {user.FirstName}, LastName: {user.LastName}");

            var profileDto = new UserProfileDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                Address = user.Address,
                City = user.City,
                District = user.District,
                PostalCode = user.PostalCode,
                ProfileImageUrl = user.ProfileImageUrl
            };

            Console.WriteLine($"[AuthService] ProfileDto created - FirstName: {profileDto.FirstName}, LastName: {profileDto.LastName}, Email: {profileDto.Email}");

            return ServiceResult<UserProfileDto>.SuccessResult("Profil bilgileri başarıyla getirildi.", profileDto);
        }

        /// <summary>
        /// Kullanıcının profil bilgilerini günceller
        /// </summary>
        public async Task<ServiceResult> UpdateUserProfileAsync(string userEmail, UserProfileDto profileDto)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");

            // Email değişikliği kontrolü
            if (user.Email != profileDto.Email)
            {
                var existingUser = await _userManager.FindByEmailAsync(profileDto.Email);
                if (existingUser != null && existingUser.Id != user.Id)
                    return ServiceResult.FailResult("Bu email adresi zaten kullanımda.");
            }

            // Telefon numarası değişikliği kontrolü
            if (user.PhoneNumber != profileDto.PhoneNumber)
            {
                var existingUser = await _userManager.Users
                    .FirstOrDefaultAsync(x => x.PhoneNumber == profileDto.PhoneNumber && x.Id != user.Id);
                if (existingUser != null)
                    return ServiceResult.FailResult("Bu telefon numarası zaten kullanımda.");
            }

            try
            {
                await unitOfWork.BeginTransactionAsync();

                // Profil bilgilerini güncelle
                user.FirstName = profileDto.FirstName;
                user.LastName = profileDto.LastName;
                user.PhoneNumber = profileDto.PhoneNumber;
                user.BirthDate = profileDto.BirthDate;
                user.Gender = profileDto.Gender;                
                user.Address = profileDto.Address;
                user.City = profileDto.City;
                user.District = profileDto.District;
                user.PostalCode = profileDto.PostalCode;
                user.ProfileImageUrl = profileDto.ProfileImageUrl;

                // Email değişikliği varsa
                if (user.Email != profileDto.Email)
                {
                    user.Email = profileDto.Email;
                    user.UserName = profileDto.Email;
                    user.NormalizedEmail = profileDto.Email.ToUpperInvariant();
                    user.NormalizedUserName = profileDto.Email.ToUpperInvariant();
                }

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    await unitOfWork.RollbackAsync(CancellationToken.None);
                    return ServiceResult.FailResult(string.Join("; ", result.Errors.Select(e => e.Description)));
                }

                await unitOfWork.SaveChangesAsync();
                await unitOfWork.CommitAsync(CancellationToken.None);

                // Oturum bilgilerini güncelle
                await _signInManager.RefreshSignInAsync(user);

                return ServiceResult.SuccessResult("Profil bilgileri başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackAsync(CancellationToken.None);
                return ServiceResult.FailResult("Profil güncellenirken hata oluştu: " + ex.Message);
            }
        }




    }
}