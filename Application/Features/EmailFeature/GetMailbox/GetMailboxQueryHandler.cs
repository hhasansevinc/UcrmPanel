using Application.ResultPattern;
using Application.Services;
using Domain.Repositories;
using MediatR;

namespace Application.Features.EmailFeature.GetMailInbox;

public class GetMailboxQueryHandler(IMailBoxDal mailBoxDal, IMailParameterDal mailParameterDal, ICurrentUserService currentUserService) : IRequestHandler<GetMailboxQuery, DataResult<List<GetMailboxQueryResponse>>>
{
    public async Task<DataResult<List<GetMailboxQueryResponse>>> Handle(GetMailboxQuery request, CancellationToken cancellationToken)
    {
        var mailParameter = await mailParameterDal.FindAsync(x => x.DistributorId == currentUserService.DistributorId, cancellationToken);
        var mailBoxList = await mailBoxDal.GetMailBoxListWithAttachmentsAsync(mailParameter.Id);
        if (mailBoxList == null || mailBoxList.Count == 0)
        {
            return DataResult<List<GetMailboxQueryResponse>>.Failure("No emails found.", System.Net.HttpStatusCode.NotFound);
        }
        var response = mailBoxList.Select(mail => new GetMailboxQueryResponse
        {
            Subject = mail.Subject,
            Body = mail.Body,
            To = mail.To,
            Cc = mail.Cc,
            Bcc = mail.Bcc,
            MailDate = mail.MailDate,
            IsSuccess = mail.IsSuccess,
            Attchments = mail.Attachments?.Select(att => new GetMailBoxAttchment
            {
                FileName = att.FileName,
                FilePath = att.FilePath,
                MimeType = att.MimeType
            }).ToList() ?? new List<GetMailBoxAttchment>()
        }).ToList();
        return DataResult<List<GetMailboxQueryResponse>>.Succeed(response);
    }
}