using App.Core.DTOs.User;
using FluentValidation;
using System.Text.RegularExpressions;

namespace App.Services.Validations.User
{
    public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordDtoValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty()
                .WithMessage("Mevcut şifre alanı zorunludur");

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .WithMessage("Yeni şifre alanı zorunludur")
                .MinimumLength(8)
                .WithMessage("Yeni şifre en az 8 karakter olmalıdır")
                .MaximumLength(100)
                .WithMessage("Yeni şifre en fazla 100 karakter olabilir")
                .Must(ContainUppercase)
                .WithMessage("Yeni şifre en az bir büyük harf içermelidir")
                .Must(ContainLowercase)
                .WithMessage("Yeni şifre en az bir küçük harf içermelidir")
                .Must(ContainDigit)
                .WithMessage("Yeni şifre en az bir rakam içermelidir")
                .Must(ContainSpecialCharacter)
                .WithMessage("Yeni şifre en az bir özel karakter içermelidir (@$!%*?&)");

            RuleFor(x => x.ConfirmNewPassword)
                .NotEmpty()
                .WithMessage("Yeni şifre tekrar alanı zorunludur")
                .Equal(x => x.NewPassword)
                .WithMessage("Yeni şifreler eşleşmiyor");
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
