using Application.ResultPattern;
using Mapster;
using MediatR;

namespace Application.Features.LicenceFeature.GetLicenceList;

public sealed record GetLicenceListQuery() : IRequest<DataResult<List<GetLicenceListQueryResponse>>>;
