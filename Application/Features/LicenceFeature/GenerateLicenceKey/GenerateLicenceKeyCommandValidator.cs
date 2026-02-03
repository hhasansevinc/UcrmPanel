using FluentValidation;

namespace Application.Features.LicenceFeature.GenerateLicenceKey;

public class GenerateLicenceKeyCommandValidator : AbstractValidator<GenerateLicenceKeyCommand>
{
    public GenerateLicenceKeyCommandValidator()
    {
        RuleFor(x => x.LicenceId)
            .GreaterThan(0)
            .WithMessage("LicenceId 0'dan büyük olmalıdır.");

        RuleFor(x => x.DistributorId)
            .GreaterThan(0)
            .WithMessage("DistributorId 0'dan büyük olmalıdır.");

        RuleFor(x => x.CreatingLicenceCount)
            .GreaterThan(0)
            .WithMessage("Oluşturulacak lisans sayısı 0'dan büyük olmalıdır.");

        RuleFor(x => x.InvoiceNumber)
            .NotEmpty()
            .WithMessage("Fatura numarası boş olamaz.")
            .MaximumLength(50)
            .WithMessage("Fatura numarası en fazla 50 karakter olabilir.");
    }
}

