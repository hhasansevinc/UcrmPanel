using System.Net;
using Application.ResultPattern;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.AgentFeature.AgentGetAll;

internal sealed class AgentGetAllQueryHandler(IAgentDal agentDal) : IRequestHandler<AgentGetAllQuery, DataResult<List<AgentGetAllQueryResponse>>>
{
    public async Task<DataResult<List<AgentGetAllQueryResponse>>> Handle(AgentGetAllQuery request, CancellationToken cancellationToken)
    {
        List<Agent> result = await agentDal.GetAllAsync();
        List<AgentGetAllQueryResponse> response = result.Adapt<List<AgentGetAllQueryResponse>>();
        return DataResult<List<AgentGetAllQueryResponse>>.Succeed(response , "işlem başarılı", response.Count());
    }
}
