using Application.ResultPattern;
using MediatR;

namespace Application.Features.LicenceFeature.GetLicenceGroupList;

public sealed record GetLicenceGroupListQuery() : IRequest<DataResult<List<GetLicenceGroupListQueryResponse>>>;
