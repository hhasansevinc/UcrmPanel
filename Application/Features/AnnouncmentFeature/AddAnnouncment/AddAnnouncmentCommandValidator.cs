using FluentValidation;

namespace Application.Features.AnnouncmentFeature.AddAnnouncment;

public class AddAnnouncmentCommandValidator : AbstractValidator<AddAnnouncmentCommand>
{
    public AddAnnouncmentCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Başlık boş olamaz.")
            .MaximumLength(100).WithMessage("Başlık en fazla 100 karakter olabilir.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("İçerik boş olamaz.")
            .MinimumLength(10).WithMessage("İçerik en az 10 karakter olmalıdır.");

        RuleFor(x => x.PublicationDate)
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("Yayın tarihi bugünden önce olamaz.");

    }
}
