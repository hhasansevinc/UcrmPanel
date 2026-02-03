using Application.ResultPattern;
using Domain.Abstract;
using MediatR;

namespace Application.Features.AgentFeature.AgentGetAll;

public sealed record AgentGetAllQuery() : IRequest<DataResult<List<AgentGetAllQueryResponse>>>, IRoleRestrictedRequest
{
    public string[] RequiredRoles => new[] { "Admin", "AgentManagement" };
}
