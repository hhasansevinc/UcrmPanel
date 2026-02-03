using FluentValidation;

namespace Application.Features.EmailFeature.SetEmailParameter;

public class SetEmailParameterCommandValidator : AbstractValidator<SetEmailParameterCommand>
{
    public SetEmailParameterCommandValidator()
    {
        RuleFor(x => x.ParameterName)
            .NotEmpty().WithMessage("Parametre adı boş olamaz.")
            .MaximumLength(150).WithMessage("Parametre adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.Smtp)
            .NotEmpty().WithMessage("SMTP adresi boş olamaz.")
            .MaximumLength(100).WithMessage("SMTP adresi en fazla 100 karakter olabilir.");

        RuleFor(x => x.Port)
            .InclusiveBetween(1, 65535).WithMessage("Port numarası 1 ile 65535 arasında olmalıdır.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta adresi boş olamaz.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifre boş olamaz.");

        RuleFor(x => x.MailUserName)
            .NotEmpty().WithMessage("Mail kullanıcı adı boş olamaz.");
    }
}
