using Application.ResultPattern;
using MediatR;

namespace Application.Features.LicenceFeature.GetMemberLicenceList;

public sealed record GetMemberLicenceListQuery(int MemberId) : IRequest<DataResult<List<GetMemberLicenceListQueryResponse>>>;
