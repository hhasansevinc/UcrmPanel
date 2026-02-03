using Application.ResultPattern;
using Domain.Enums;
using MediatR;

namespace Application.Features.MemberFeature.CreateMember;

public sealed record CreateMemberCommand(string FirmName, string ContactPerson, string PhoneNumber,string MainUserName, string MainUserSurname, string EmailAdress, string MemberHost , IntegrationPrograms IntegrationPrograms) : IRequest<Result>;
