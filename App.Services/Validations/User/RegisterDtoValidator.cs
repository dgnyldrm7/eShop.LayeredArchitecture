using App.Core.DTOs.User;
using FluentValidation;
using System.Text.RegularExpressions;

namespace App.Services.Validations.User
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("Ad alanı zorunludur")
                .MaximumLength(50)
                .WithMessage("Ad en fazla 50 karakter olabilir")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$")
                .WithMessage("Ad sadece harf ve boşluk içerebilir");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("Soyad alanı zorunludur")
                .MaximumLength(50)
                .WithMessage("Soyad en fazla 50 karakter olabilir")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$")
                .WithMessage("Soyad sadece harf ve boşluk içerebilir");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email alanı zorunludur")
                .EmailAddress()
                .WithMessage("Geçerli bir email adresi giriniz")
                .MaximumLength(100)
                .WithMessage("Email adresi en fazla 100 karakter olabilir");            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Telefon numarası alanı zorunludur")
                .Matches(@"^\+90 \(\d{3}\) \d{3} \d{2} \d{2}$")
                .WithMessage("Geçerli bir Türkiye telefon numarası giriniz (örn: +90 (555) 123 45 67)");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Şifre alanı zorunludur")
                .MinimumLength(8)
                .WithMessage("Şifre en az 8 karakter olmalıdır")
                .MaximumLength(100)
                .WithMessage("Şifre en fazla 100 karakter olabilir")
                .Must(ContainUppercase)
                .WithMessage("Şifre en az bir büyük harf içermelidir")
                .Must(ContainLowercase)
                .WithMessage("Şifre en az bir küçük harf içermelidir")
                .Must(ContainDigit)
                .WithMessage("Şifre en az bir rakam içermelidir")
                .Must(ContainSpecialCharacter)
                .WithMessage("Şifre en az bir özel karakter içermelidir (@$!%*?&)");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage("Şifre tekrar alanı zorunludur")
                .Equal(x => x.Password)
                .WithMessage("Şifreler eşleşmiyor");

            RuleFor(x => x.AcceptTerms)
                .Must(x => x == true)
                .WithMessage("Kullanım şartlarını kabul etmelisiniz");
        }

        private static bool ContainUppercase(string password)
        {
            return !string.IsNullOrEmpty(password) && Regex.IsMatch(password, @"[A-Z]");
        }

        private static bool ContainLowercase(string password)
        {
            return !string.IsNullOrEmpty(password) && Regex.IsMatch(password, @"[a-z]");
        }

        private static bool ContainDigit(string password)
        {
            return !string.IsNullOrEmpty(password) && Regex.IsMatch(password, @"\d");
        }

        private static bool ContainSpecialCharacter(string password)
        {
            return !string.IsNullOrEmpty(password) && Regex.IsMatch(password, @"[@$!%*?&]");
        }
    }
}
