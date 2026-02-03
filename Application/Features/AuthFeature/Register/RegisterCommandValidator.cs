using FluentValidation;

namespace Application.Features.AuthFeature.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email alanı boş olamaz.")
            .EmailAddress().WithMessage("Geçerli bir email adresi giriniz.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre alanı boş olamaz.")
                .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");

            RuleFor(x => x.PasswordConfirm)
                .NotEmpty().WithMessage("Şifre tekrar alanı boş olamaz.")
                .Equal(x => x.Password).WithMessage("Şifreler birbiriyle uyuşmuyor.");

            RuleFor(x => x.DistributorId)
                .GreaterThan(0).WithMessage("Geçerli bir Bayi Seçiniz.");
        }
    }

}
