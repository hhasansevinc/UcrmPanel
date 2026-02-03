using FluentValidation;

namespace Application.BasketFeature.DeleteBasketItem;

public class DeleteBasketItemCommandValidator : AbstractValidator<DeleteBasketItemCommand>
{
    public DeleteBasketItemCommandValidator()
    {
        RuleFor(x => x.BasketItemId)
                .GreaterThan(0)
                .WithMessage("Basket öğesi ID'si 0'dan büyük olmalıdır.");

        RuleFor(x => x.LicenceQuantity)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Lisans adedi negatif olamaz.");
    }
}
