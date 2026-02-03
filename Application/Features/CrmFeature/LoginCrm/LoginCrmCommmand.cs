using Application.ResultPattern;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Features.CrmFeature.LoginCrm;

public sealed record LoginCrmCommmand(int MemberNumber, string Email, string Password) : IRequest<DataResult<LoginCrmCommmandResponse>>;

