using Application.ResultPattern;
using MediatR;

namespace Application.Features.LicenceFeature.GetDistributorLicenceKeys;

public sealed record  GetDistributorLicenceKeysQuery(bool onlyActiveKey, int DistributorId) : IRequest<DataResult<List<GetDistributorLicenceKeysQueryResponse>>>;
