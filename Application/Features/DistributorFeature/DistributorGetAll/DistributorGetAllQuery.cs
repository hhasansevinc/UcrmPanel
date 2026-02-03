using Application.ResultPattern;
using MediatR;

namespace Application.Features.DistributorFeature.DistributorGetAll;

public sealed record DistributorGetAllQuery() : IRequest<DataResult<List<DistributorGetAllQueryResponse>>>;
