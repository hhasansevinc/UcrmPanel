using Application.ResultPattern;
using Application.Services;
using Domain.Abstract;
using Domain.Dtos;
using Domain.Repositories;
using MediatR;

namespace Application.Features.TicketFeature.ResponsesTicket;

public class ResponsesTicketCommandHandler(ITicketDal ticketDal, IUnitOfWork unitOfWork, IEmailService emailService) : IRequestHandler<ResponsesTicketCommand, Result>
{
    public async Task<Result> Handle(ResponsesTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await ticketDal.FindAsync(x => x.Id == request.Id);
        if (ticket == null) return Result.Failure("Cevaplamak istediğiniz ticket bulunamadı");
        ticket.IsAnswered = request.IsClosed;
        ticket.InteractionNotes = request.InteractionNotes;
        await unitOfWork.SaveChangesAsync();
        EmailRequestByDefaultSettingDto emailRequestDto = new EmailRequestByDefaultSettingDto
        {
            TargetMailAdress = ticket.ContactInfo,
            Subject = "Ticket Cevabı",
            MailSignature = "<br><br>UCRM Ekibi",
            MailBody = $"Merhaba {ticket.UserName},<br><br>Ticket ID: {ticket.Id} için cevabınız:<br><br>{request.InteractionNotes}<br><br>Teşekkürler,<br>UCRM Ekibi",
        };
        var result = await emailService.SendSystemEmailAsync(emailRequestDto);
        if (result)
            return Result.Succeed();

        return Result.Succeed("Ticket cevaplandı , mail gönderme işlemi başarısız");
    }
}
