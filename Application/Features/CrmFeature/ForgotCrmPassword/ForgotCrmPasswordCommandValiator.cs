using FluentValidation;

namespace Application.Features.CrmFeature.ForgotCrmPassword
{
    public class ForgotCrmPasswordCommandValiator : AbstractValidator<ForgotCrmPasswordCommand>
    {
        public ForgotCrmPasswordCommandValiator()
        {
            RuleFor(x => x.MemberNumber)
                .GreaterThan(0)
                .WithMessage("Üye numarası 0'dan büyük olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("E-posta adresi boş olamaz.")
                .EmailAddress()
                .WithMessage("Geçerli bir e-posta adresi giriniz.");
        }
    }
}

