using FluentValidation;

namespace Application.Features.PaymentFeature.PaymentConfirmation;

public class PaymentConfirmationCommandValidator : AbstractValidator<PaymentConfirmationCommand>
{
    public PaymentConfirmationCommandValidator()
    {
      
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Tutar 0'dan büyük olmalıdır.");

        RuleFor(x => x.ClientIp)
            .NotEmpty().WithMessage("IP adresi boş olamaz.")
            .Matches(@"^(?:[0-9]{1,3}\.){3}[0-9]{1,3}$").WithMessage("Geçerli bir IP adresi giriniz.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.");

        RuleFor(x => x.CardNumber)
            .CreditCard().WithMessage("Geçerli bir kart numarası giriniz.");

        RuleFor(x => x.CardHolderName)
            .NotEmpty().WithMessage("Kart sahibinin adı boş olamaz.");

        RuleFor(x => x.Cvv)
            .InclusiveBetween(100, 999).WithMessage("CVV 3 haneli olmalıdır.");
    }
}
