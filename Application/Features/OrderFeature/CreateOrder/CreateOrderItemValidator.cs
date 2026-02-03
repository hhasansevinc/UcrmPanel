using FluentValidation;

namespace Application.Features.OrderFeature.CreateOrder;

public class CreateOrderItemValidator : AbstractValidator<CreateOrderItem>
{
    public CreateOrderItemValidator()
    {
        RuleFor(x => x.LicenceId)
            .GreaterThan(0).WithMessage("Lisans seçimi zorunludur.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Fiyat sıfır veya pozitif olmalıdır.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Adet sıfırdan büyük olmalıdır.");

        RuleFor(x => x.TotalAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Toplam tutar sıfır veya pozitif olmalıdır.");

        RuleFor(x => x.Note)
            .MaximumLength(500).WithMessage("Not en fazla 500 karakter olabilir.")
            .When(x => !string.IsNullOrEmpty(x.Note));
    }
}
