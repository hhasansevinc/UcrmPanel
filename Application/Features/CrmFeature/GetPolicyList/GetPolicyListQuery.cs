using Application.ResultPattern;
using MediatR;

namespace Application.Features.CrmFeature.GetPolicyList;

public sealed record GetPolicyListQuery() : IRequest<DataResult<List<GetPolicyListQueryResponse>>>;
