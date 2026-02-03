using Domain.Enums;
using FluentValidation;

namespace Application.Features.AgentFeature.CreateAgent;

public sealed class CreateAgentCommandValidator : AbstractValidator<CreateAgentCommand>
{
    public CreateAgentCommandValidator()
    {
        RuleFor(x => x.Version)
         .NotEmpty().WithMessage("Versiyon bilgisi boş olamaz.")
         .MaximumLength(10).WithMessage("Versiyon en fazla 10 karakter olabilir.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("İsim alanı boş olamaz.")
            .MaximumLength(50).WithMessage("İsim en fazla 50 karakter olabilir.");

        RuleFor(x => x.FileUrl)
            .NotEmpty().WithMessage("Dosya URL'si boş olamaz.")
            .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute))
            .WithMessage("Geçerli bir URL giriniz.");
        RuleFor(x => x.IntegratedProgram)
            .Must(value => Enum.IsDefined(typeof(IntegrationPrograms), value))
            .WithMessage("Entegre olduğu program geçersiz.");
    }
}
