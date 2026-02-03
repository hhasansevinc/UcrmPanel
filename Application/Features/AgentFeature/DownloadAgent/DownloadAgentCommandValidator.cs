using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.AgentFeature.DownloadAgent
{
    public sealed class DownloadAgentCommandValidator : AbstractValidator<DownloadAgentCommand>
    {
        public DownloadAgentCommandValidator()
        {
            RuleFor(x => x.MemberNumber)
            .GreaterThan(0).WithMessage("Üye numarası sıfırdan büyük olmalıdır.")
            .NotNull().WithMessage("Üye numarası boş olamaz.");
        }
    }
}
