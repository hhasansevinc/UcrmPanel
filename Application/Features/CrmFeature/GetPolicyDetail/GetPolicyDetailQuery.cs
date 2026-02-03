using Application.ResultPattern;
using MediatR;

namespace Application.Features.CrmFeature.GetPolicyDetail;

public sealed record GetPolicyDetailQuery(int Id) : IRequest<DataResult<GetPolicyDetailQueryResponse>>;
