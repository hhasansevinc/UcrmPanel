using Application.ResultPattern;
using MediatR;

namespace Application.Features.CrmFeature.ForgotCrmPassword;

public sealed record ForgotCrmPasswordCommand(int MemberNumber, string Email) : IRequest<Result>;

