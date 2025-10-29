using App.Core.DTOs.User;
using FluentValidation;

namespace App.Services.Validations.User
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email alanı zorunludur")
                .EmailAddress()
                .WithMessage("Geçerli bir email adresi giriniz")
                .MaximumLength(100)
                .WithMessage("Email adresi en fazla 100 karakter olabilir");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Şifre alanı zorunludur")
                .MinimumLength(6)
                .WithMessage("Şifre en az 6 karakter olmalıdır")
                .MaximumLength(100)
                .WithMessage("Şifre en fazla 100 karakter olabilir");
        }
    }
}
