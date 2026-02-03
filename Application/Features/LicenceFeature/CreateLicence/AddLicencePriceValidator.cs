using FluentValidation;

namespace Application.Features.LicenceFeature.CreateLicence;

public class AddLicencePriceValidator : AbstractValidator<AddLicencePrice>
{
    public AddLicencePriceValidator()
    {
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");

        RuleFor(x => x.DiscountRate)
            .InclusiveBetween(0, 1).WithMessage("İndirim oranı 0 ile 1 arasında olmalıdır (örnek: 0.25 = %25).");

        RuleFor(x => x.NetPrice)
            .Must((model, netPrice) =>
            {
                var expected = Math.Round(model.Price * (1 - model.DiscountRate), 2);
                return Math.Round(netPrice, 2) == expected;
            })
            .WithMessage("Net fiyat, fiyat * (1 - indirim oranı) şeklinde hesaplanmalıdır.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Başlangıç tarihi boş olamaz.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .When(x => x.EndDate.HasValue)
            .WithMessage("Bitiş tarihi, başlangıç tarihinden sonra olmalıdır.");
    }
}
