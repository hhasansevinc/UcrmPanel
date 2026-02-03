using FluentValidation;

namespace Application.Features.SmsFeature.SendSms;

public class SendSmsCommandValidator : AbstractValidator<SendSmsCommand>
{
    public SendSmsCommandValidator()
    {
        RuleFor(x => x.Message).NotEmpty().WithMessage("Lütfen Göndermek İstediğiniz Mesajı Giriniz.").NotNull().WithMessage("Mesaj Alanı Boş Olamaz");
        RuleFor(x => x.MemberNumber).NotEmpty().WithMessage("Lütfen Hangi Üyeye mesaj göndermek istediğiniz Seçiniz.").NotNull().WithMessage("Üye Numarası Boş Olamaz");
    }
}
