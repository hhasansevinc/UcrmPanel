using Domain.Enums;
using FluentValidation;

namespace Application.Features.LicenceFeature.CreateLicence;

public class CreateLicenceCommandValidator : AbstractValidator<CreateLicenceCommand>
{
    public CreateLicenceCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Lisans adı boş olamaz.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Lisans kodu boş olamaz.");

        RuleFor(x => x.PeriodeDay)
            .GreaterThan(0).WithMessage("Periyot günü 0'dan büyük olmalıdır.");

        RuleFor(x => x.ValidityMountCount)
            .GreaterThan(0).WithMessage("Geçerlilik süresi (ay) 0'dan büyük olmalıdır.");

        RuleFor(x => x.LicenceGroupId)
            .GreaterThan(0).WithMessage("Lisans grup ID'si geçerli olmalıdır.");

        RuleFor(x => x.LicencePrices)
            .NotNull().WithMessage("Lisans fiyat listesi boş olamaz.")
            .NotEmpty().WithMessage("Lisans fiyat listesi en az bir kayıt içermelidir.")
            .Must(ContainAllPriceTypes)
            .WithMessage("Lisans fiyat listesi, PriceType enum'undaki tüm değerleri içermelidir.");

        RuleForEach(x => x.LicencePrices)
            .SetValidator(new AddLicencePriceValidator());
    }

    private bool ContainAllPriceTypes(List<AddLicencePrice> prices)
    {
        var requiredTypes = Enum.GetValues(typeof(PriceType)).Cast<PriceType>();
        var givenTypes = prices.Select(p => p.PriceType).Distinct();
        return requiredTypes.All(type => givenTypes.Contains(type));
    }
}
