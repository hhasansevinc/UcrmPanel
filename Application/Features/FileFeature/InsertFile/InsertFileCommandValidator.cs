using FluentValidation;

namespace Application.Features.FileFeature.InsertFile;

public class InsertFileCommandValidator : AbstractValidator<InsertFileCommand>
{
    public InsertFileCommandValidator()
    {
        RuleFor(x => x.file).NotNull().WithMessage("Dosya boş olamaz.");
        RuleFor(x => x.file.Length).GreaterThan(0).WithMessage("Dosya boyutu 0'dan büyük olmalıdır.");
        RuleFor(x => x.file.FileName).NotEmpty().WithMessage("Dosya adı boş olamaz.");
    }
}
