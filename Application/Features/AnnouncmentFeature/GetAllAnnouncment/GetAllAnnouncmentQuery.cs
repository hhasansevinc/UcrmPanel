using Application.ResultPattern;
using MediatR;

namespace Application.Features.AnnouncmentFeature.GetAllAnnouncment;

public sealed record GetAllAnnouncmentQuery() : IRequest<DataResult<List<GetAllAnnouncmentQueryResponse>>>;
