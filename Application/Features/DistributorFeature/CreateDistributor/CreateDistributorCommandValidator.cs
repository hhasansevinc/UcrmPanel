using FluentValidation;

namespace Application.Features.DistributorFeature.CreateDistributor;

public sealed class CreateDistributorCommandValidator : AbstractValidator<CreateDistributorCommand>
{
    public CreateDistributorCommandValidator()
    {
        RuleFor(x => x.Name)
       .NotEmpty().WithMessage("İsim alanı boş olamaz.")
       .MaximumLength(100).WithMessage("İsim en fazla 100 karakter olabilir.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon numarası boş olamaz.")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Geçerli bir telefon numarası giriniz.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta adresi boş olamaz.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");
    }
}
