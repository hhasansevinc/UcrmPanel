using FluentValidation;

namespace Application.Features.MemberFeature.SetMemberInvoiceInfo;

public class SetMemberInvoiceInfoCommandValidator : AbstractValidator<SetMemberInvoiceInfoCommand>
{
    public SetMemberInvoiceInfoCommandValidator()
    {
        RuleFor(x => x.MemberId)
            .NotNull()
            .WithMessage("Üye Id boş olamaz ");
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Başlık boş olamaz ve en fazla 100 karakter olmalıdır ");
        RuleFor(x => x.TaxOffice)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Vergi Dairesi boş olamaz ve en fazla 100 karakter olmalıdır ");
        RuleFor(x => x.TaxNumber)
            .NotEmpty()
            .MaximumLength(20)
            .WithMessage("Vergi Numarası boş olamaz ve en fazla 20 karakter olmalıdır ");
        RuleFor(x => x.AddressStreet)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("Adres Sokak boş olamaz ve en fazla 200 karakter olmalıdır");
        RuleFor(x => x.AddressDistrict)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Adres Mahalle boş olamaz ve en fazla 100 karakter olmalıdır");
        RuleFor(x => x.AddressAvenue)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Adres Cadde boş olamaz ve en fazla 100 karakter olmalıdır");
        RuleFor(x => x.AddressPostalCode)
            .NotNull()
            .WithMessage("Posta Kodu boş olamaz");
        RuleFor(x => x.AddressCity)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Şehir boş olamaz ve en fazla 100 karakter olmalıdır");
        RuleFor(x => x.AddressTown)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("İlçe boş olamaz ve en fazla 100 karakter olmalıdır");
        RuleFor(x => x.AddressCountry)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Ülke boş olamaz ve en fazla 100 karakter olmalıdır");
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MaximumLength(20)
            .WithMessage("Telefon Numarası boş olamaz ve en fazla 20 karakter olmalıdır");
    }
}
