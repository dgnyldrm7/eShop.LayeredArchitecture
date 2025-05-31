using App.Core.DTOs.User;
using FluentValidation;
using System.Text.RegularExpressions;

namespace App.Services.Validations.User
{
    public class UserProfileDtoValidator : AbstractValidator<UserProfileDto>
    {
        public UserProfileDtoValidator()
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
                .WithMessage("Email adresi en fazla 100 karakter olabilir");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage("Telefon numarası alanı zorunludur")
                .Matches(@"^\+90 \(\d{3}\) \d{3} \d{2} \d{2}$")
                .WithMessage("Geçerli bir Türkiye telefon numarası giriniz (örn: +90 (555) 123 45 67)");

            RuleFor(x => x.BirthDate)
                .Must(BeValidAge)
                .WithMessage("Yaş 13 ile 120 arasında olmalıdır")
                .When(x => x.BirthDate.HasValue);

            RuleFor(x => x.Address)
                .MaximumLength(200)
                .WithMessage("Adres en fazla 200 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Address));

            RuleFor(x => x.City)
                .MaximumLength(50)
                .WithMessage("Şehir en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.City));

            RuleFor(x => x.District)
                .MaximumLength(50)
                .WithMessage("İlçe en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.District));

            RuleFor(x => x.PostalCode)
                .Matches(@"^\d{5}$")
                .WithMessage("Posta kodu 5 haneli bir sayı olmalıdır")
                .When(x => !string.IsNullOrEmpty(x.PostalCode));
        }

        private static bool BeValidAge(DateTime? birthDate)
        {
            if (!birthDate.HasValue) return true;
            
            var age = DateTime.Today.Year - birthDate.Value.Year;
            if (birthDate.Value.Date > DateTime.Today.AddYears(-age)) age--;
            
            return age >= 13 && age <= 120;
        }
    }
}
