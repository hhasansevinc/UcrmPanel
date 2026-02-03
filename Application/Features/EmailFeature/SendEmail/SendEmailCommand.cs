using Application.ResultPattern;
using MediatR;

namespace Application.Features.EmailFeature.SendEmail;

public sealed record SendEmailCommand(string[] TargetEmailAdresses, string Subject, string MailBody, string[] CcMails, string[] BccMails) : IRequest<Result>;
