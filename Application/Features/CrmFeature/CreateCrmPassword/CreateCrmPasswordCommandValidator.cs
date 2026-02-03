using FluentValidation;

namespace Application.Features.CrmFeature.ChangeCrmPassword
{
    public class CreateCrmPasswordCommandValidator : AbstractValidator<CreateCrmPasswordCommand>
    {
        public CreateCrmPasswordCommandValidator()
        {
            RuleFor(x => x.PassCreationCode)
                .NotEmpty().WithMessage("Şifre oluşturma kodu boş olamaz.");

            RuleFor(x => x.MemberNumber)
                .GreaterThan(0).WithMessage("Üye numarası pozitif bir sayı olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş olamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Şifre boş olamaz.")
                .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");

            RuleFor(x => x.PasswordConfirm)
                .Equal(x => x.Password).WithMessage("Şifre ve şifre tekrarı aynı olmalıdır.");
        }
    }
}
