using FluentValidation;

namespace Application.Features.AnnouncmentFeature.UpdateAnnouncment
{
    public class UpdateAnnouncmentCommandValidator : AbstractValidator<UpdateAnnouncmentCommand>
    {
        public UpdateAnnouncmentCommandValidator()
        {
            RuleFor(x => x.Id)
           .GreaterThan(0).WithMessage("Geçerli bir ID girilmelidir.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Başlık boş olamaz.")
                .MaximumLength(200).WithMessage("Başlık en fazla 200 karakter olabilir.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("İçerik boş olamaz.")
                .MaximumLength(5000).WithMessage("İçerik en fazla 5000 karakter olabilir.");

            RuleFor(x => x.PublicationDate)
                .GreaterThan(DateTime.Now).WithMessage("Yayın tarihi GEÇMİŞ TARİH OLAMAZ.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}