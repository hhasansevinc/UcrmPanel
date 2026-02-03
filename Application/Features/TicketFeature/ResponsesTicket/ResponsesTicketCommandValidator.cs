using FluentValidation;

namespace Application.Features.TicketFeature.ResponsesTicket;

public class ResponsesTicketCommandValidator : AbstractValidator<ResponsesTicketCommand>
{
    public ResponsesTicketCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Geçerli bir Ticket ID giriniz.");
        RuleFor(x => x.InteractionNotes)
            .NotEmpty().WithMessage("Etkileþim notu boþ olamaz.")
            .MaximumLength(10000).WithMessage("Etkileþim notu en fazla 10000 karakter olabilir.");
    
    }
}
