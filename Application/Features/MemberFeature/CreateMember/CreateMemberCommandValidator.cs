using FluentValidation;

namespace Application.Features.MemberFeature.CreateMember;

public class CreateMemberCommandValidator : AbstractValidator<CreateMemberCommand>
{
    public CreateMemberCommandValidator()
    {
        RuleFor(x => x.FirmName)
                   .NotEmpty().WithMessage("Firma adı boş olamaz.")
                   .MaximumLength(100).WithMessage("Firma adı en fazla 100 karakter olmalıdır.");

        RuleFor(x => x.ContactPerson)
            .NotEmpty().WithMessage("İlgili kişi adı boş olamaz.")
            .MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon numarası boş olamaz.")
            .Matches(@"^\+?[0-9\s\-]{10,15}$")
            .WithMessage("Geçerli bir telefon numarası girin.");

        RuleFor(x => x.MainUserName)
            .NotEmpty().WithMessage("Kullanıcı adı boş olamaz.")
            .MaximumLength(50);

        RuleFor(x => x.MainUserSurname)
            .NotEmpty().WithMessage("Kullanıcı soyadı boş olamaz.")
            .MaximumLength(50);

        RuleFor(x => x.EmailAdress)
            .NotEmpty().WithMessage("Email adresi boş olamaz.")
            .EmailAddress().WithMessage("Geçerli bir email adresi girin.");

        RuleFor(x => x.MemberHost)
            .NotEmpty().WithMessage("Üyelik host bilgisi boş olamaz.")
            .MaximumLength(100);

        //RuleFor(x => x.MainUserPassword)
        //    .NotEmpty().WithMessage("Şifre boş olamaz.")
        //    .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.")
        //    .Matches(@"[A-Z]+").WithMessage("Şifre en az bir büyük harf içermelidir.")
        //    .Matches(@"[a-z]+").WithMessage("Şifre en az bir küçük harf içermelidir.")
        //    .Matches(@"\d+").WithMessage("Şifre en az bir rakam içermelidir.")
        //    .Matches(@"[\@\!\?\*\.]+").WithMessage("Şifre en az bir özel karakter içermelidir (@ ! ? * .)");
    }
}
