using App.Core.DTOs.User;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Result;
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
        public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            this.unitOfWork = unitOfWork;
        }        /// <summary>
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
                return ServiceResult.FailResult("Bu kullanıcı banlanmış.");            // Şifre doğru mu?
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

                // Claims ile giriş yaptır
                await _signInManager.SignInWithClaimsAsync(user, isPersistent: loginDto.RememberMe, claims);

                return ServiceResult.SuccessResult("Sisteme giriş yapıldı", user);
            }
            else
            {
                // Hatalı giriş sayısını artır (kilitlenme için) Birer birer arttırırız!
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
            };

            try
            {
                // Transaction!!
                await unitOfWork.BeginTransactionAsync(CancellationToken.None);

                var result = await _userManager.CreateAsync(newUser, model.Password);

                if (!result.Succeeded)
                {
                    await unitOfWork.RollbackAsync(CancellationToken.None);
                    return ServiceResult.FailResult(string.Join("; ", result.Errors.Select(e => e.Description)));
                }

                await unitOfWork.SaveChangesAsync(CancellationToken.None);
                await unitOfWork.CommitAsync(CancellationToken.None);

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
        }

        public async Task<ServiceResult> SendEmailConfirmationAsync(string userEmail, Func<string, string, string> confirmationLinkBuilder)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");
            if (user.EmailConfirmed)
                return ServiceResult.FailResult("Email zaten onaylanmış.");

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmationLink = confirmationLinkBuilder(user.Id, token);
            // TODO: Mail gönderme servisi ile confirmationLink gönderilmeli
            // örn: await _mailService.SendEmailAsync(user.Email, "Email Onayı", confirmationLink);
            return ServiceResult.SuccessResult("Onay maili gönderildi.");
        }

        public async Task<ServiceResult> SendPasswordResetEmailAsync(string userEmail, Func<string, string, string> resetLinkBuilder)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetLink = resetLinkBuilder(user.Id, token);
            // TODO: Mail gönderme servisi ile resetLink gönderilmeli
            // örn: await _mailService.SendEmailAsync(user.Email, "Şifre Sıfırlama", resetLink);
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
        }
    }
}
