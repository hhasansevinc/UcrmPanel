using FluentValidation;

namespace Application.Features.TicketFeature.CreateTicket;

public sealed class CreateTicketCommandValidator : AbstractValidator<CreateTicketCommand>
{
    public CreateTicketCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotNull()
            .WithMessage("Kullanıcı ID boş olamaz.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Başlık alanı zorunludur.")
            .MaximumLength(100)
            .WithMessage("Başlık en fazla 100 karakter olabilir.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Açıklama alanı zorunludur.")
            .MaximumLength(1000)
            .WithMessage("Açıklama en fazla 1000 karakter olabilir.");

        RuleFor(x => x.ContactInfo)
            .NotEmpty()
            .WithMessage("İletişim bilgisi zorunludur.")
            .MaximumLength(200)
            .WithMessage("İletişim bilgisi en fazla 200 karakter olabilir.");

        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("Kullanıcı adı zorunludur.");
    }
}
