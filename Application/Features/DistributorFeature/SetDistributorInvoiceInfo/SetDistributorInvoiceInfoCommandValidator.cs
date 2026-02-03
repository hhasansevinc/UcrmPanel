using FluentValidation;

namespace Application.Features.DistributorFeature.SetDistributorInvoiceInfo
{
    public class SetDistributorInvoiceInfoCommandValidator : AbstractValidator<SetDistributorInvoiceInfoCommand>
    {
        public SetDistributorInvoiceInfoCommandValidator()
        {
            RuleFor(x => x.DistributorId)
                .NotNull()
                .WithMessage("Bayi Id boş olamaz / Distributor Id cannot be null");
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("Başlık boş olamaz ve en fazla 100 karakter olmalıdır / Title cannot be empty and must be at most 100 characters");
            RuleFor(x => x.TaxOffice)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("Vergi Dairesi boş olamaz ve en fazla 100 karakter olmalıdır / Tax Office cannot be empty and must be at most 100 characters");
            RuleFor(x => x.TaxNumber)
                .NotEmpty()
                .MaximumLength(20)
                .WithMessage("Vergi Numarası boş olamaz ve en fazla 20 karakter olmalıdır / Tax Number cannot be empty and must be at most 20 characters");
            RuleFor(x => x.AddressStreet)
                .NotEmpty()
                .MaximumLength(200)
                .WithMessage("Adres Sokak boş olamaz ve en fazla 200 karakter olmalıdır / Address Street cannot be empty and must be at most 200 characters");
            RuleFor(x => x.AddressDistrict)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("Adres Mahalle boş olamaz ve en fazla 100 karakter olmalıdır / Address District cannot be empty and must be at most 100 characters");
            RuleFor(x => x.AddressAvenue)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("Adres Cadde boş olamaz ve en fazla 100 karakter olmalıdır / Address Avenue cannot be empty and must be at most 100 characters");
            RuleFor(x => x.AddressPostalCode)
                .NotNull()
                .WithMessage("Posta Kodu boş olamaz / Postal Code cannot be empty");
            RuleFor(x => x.AddressCity)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("Şehir boş olamaz ve en fazla 100 karakter olmalıdır / City cannot be empty and must be at most 100 characters");
            RuleFor(x => x.AddressTown)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("İlçe boş olamaz ve en fazla 100 karakter olmalıdır / Town cannot be empty and must be at most 100 characters");
            RuleFor(x => x.AddressCountry)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("Ülke boş olamaz ve en fazla 100 karakter olmalıdır / Country cannot be empty and must be at most 100 characters");
            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .MaximumLength(20)
                .WithMessage("Telefon Numarası boş olamaz ve en fazla 20 karakter olmalıdır / Phone Number cannot be empty and must be at most 20 characters");
        }
    }


}
