using FluentValidation;

namespace Application.Features.CrmFeature.LoginCrm;

public class LoginCrmCommmandValidator : AbstractValidator<LoginCrmCommmand>
{
    public LoginCrmCommmandValidator()
    {
        RuleFor(x => x.MemberNumber)
            .NotNull().WithMessage("Üye numarası boş olamaz.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email alanı boş olamaz.")
            .EmailAddress().WithMessage("Geçerli bir email adresi giriniz.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifre alanı boş olamaz.");
    }
}

