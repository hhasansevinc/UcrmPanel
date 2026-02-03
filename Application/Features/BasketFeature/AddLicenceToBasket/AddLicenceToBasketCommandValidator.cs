using FluentValidation;

namespace Application.BasketFeature.AddLicenceToBasket;

public class AddLicenceToBasketCommandValidator : AbstractValidator<AddLicenceToBasketCommand>
{
    public AddLicenceToBasketCommandValidator()
    {
        RuleFor(x => x.LicenceId).GreaterThan(0).WithMessage("Bir lisans seçmelisiniz.");

        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Adet en az 1 olmalıdır.");

        RuleFor(x => x.Description).MaximumLength(250).WithMessage("Açıklama en fazla 250 karakter olabilir.");
    }
}
