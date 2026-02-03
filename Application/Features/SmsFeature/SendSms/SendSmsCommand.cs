using Application.ResultPattern;
using MediatR;

namespace Application.Features.SmsFeature.SendSms;

public sealed record SendSmsCommand(int MemberNumber, string Message) : IRequest<Result>;
