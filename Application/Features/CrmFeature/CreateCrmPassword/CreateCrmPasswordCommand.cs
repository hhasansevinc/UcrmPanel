using Application.Features.CrmFeature.LoginCrm;
using Application.ResultPattern;
using MediatR;

namespace Application.Features.CrmFeature.ChangeCrmPassword;

public sealed record CreateCrmPasswordCommand(string PassCreationCode, int MemberNumber, string Email, string Password, string PasswordConfirm) : IRequest<DataResult<object>>;
