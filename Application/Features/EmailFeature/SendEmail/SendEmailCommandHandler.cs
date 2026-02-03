using Application.Helpers.Crypto;
using Application.Helpers.File;
using Application.ResultPattern;
using Application.Services;
using Domain.Abstract;
using Domain.Dtos;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using MediatR;

namespace Application.Features.EmailFeature.SendEmail;

public class SendEmailCommandHandler(IEmailService _emailService, ICurrentUserService currentUser, IMailParameterDal mailParameterDal, IMailBoxDal mailBoxDal, IUnitOfWork unitOfWork) : IRequestHandler<SendEmailCommand, Result>
{

    public async Task<Result> Handle(SendEmailCommand request, CancellationToken cancellationToken)
    {
        var mailParameter = await mailParameterDal.FindAsync(x => x.DistributorId == currentUser.DistributorId);
        var targetEmailsString = string.Join(",", request.TargetEmailAdresses);
        MailBox mailBox = new MailBox
        {
            Bcc = string.Join(",", request.BccMails),
            Cc = string.Join(",", request.CcMails),
            Body = request.MailBody,
            IsSuccess = false,
            MailDate = DateTime.Now,
            MailBoxType = MailBoxType.Outgoing,
            MailParamId = mailParameter.Id,
            Subject = request.Subject,
            To = targetEmailsString,
        };

        var emailRequestDto = new EmailRequestDto
        {
            SenderMailAdress = mailParameter.Email,
            SenderMailUserName = mailParameter.MailUserName,
            SenderPassword = MailCryptoHelper.Decrypt(mailParameter.Password),
            TargetMailAdress = targetEmailsString,
            Subject = request.Subject,
            MailBody = request.MailBody,
            CcMails = request.CcMails,
            BccMails = request.BccMails,
            Ssl = mailParameter.Ssl,
            Smtp = mailParameter.Smtp,
            Port = mailParameter.Port
        };

        var result = _emailService.SendEmailAsync(emailRequestDto);
        if (result)
            mailBox.IsSuccess = true;

        await mailBoxDal.AddAsync(mailBox);
        await unitOfWork.SaveChangesAsync();
        if (!result)
            return Result.Failure($"Email gönderilemedi: {targetEmailsString}");
        return Result.Succeed("Email başarıyla gönderildi.");
    }
}
