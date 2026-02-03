using Application.ResultPattern;
using MediatR;

namespace Application.Features.AnnouncmentFeature.GetAnnouncmentListForCrm;

public sealed record AnnouncmentListForCrmQuery() : IRequest<DataResult<List<AnnouncmentListForCrmQueryResponse>>>;
