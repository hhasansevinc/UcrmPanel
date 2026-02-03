using FluentValidation;

namespace Application.Features.LicenceFeature.LicenceActivation
{
    public class LicenceActivationCommandValidator:AbstractValidator<LicenceActivationCommand>
    {
        public LicenceActivationCommandValidator()
        {
            RuleFor(x => x.LicenceKey)
            .NotEmpty().WithMessage("Lisans anahtarı boş olamaz.");

            RuleFor(x => x.MemberId)
           .GreaterThan(0).WithMessage("Geçerli bir üye ID girilmelidir.");
        }
    }
}
