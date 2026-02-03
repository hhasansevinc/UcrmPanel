using FluentValidation;

namespace Application.Features.OrderFeature.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.DistributorId)
            .GreaterThan(0).WithMessage("Bayi bilgisi (DistributorId) zorunludur.");

        RuleFor(x => x.PaymentDueDayCount)
            .GreaterThanOrEqualTo(0).WithMessage("Vade günü sıfır veya daha büyük olmalıdır.");

        RuleFor(x => x.ResponsibilityCenter)
            .GreaterThan(0).WithMessage("Sorumluluk merkezi seçilmelidir.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("Toplam tutar sıfırdan büyük olmalıdır.");

        RuleFor(x => x.PaymentMethod)
            .IsInEnum().WithMessage("Geçersiz ödeme yöntemi.");

        RuleFor(x => x.CreateOrderItems)
            .NotEmpty().WithMessage("En az bir lisans kalemi eklenmelidir.");

        RuleForEach(x => x.CreateOrderItems).SetValidator(new CreateOrderItemValidator());
    }
}
