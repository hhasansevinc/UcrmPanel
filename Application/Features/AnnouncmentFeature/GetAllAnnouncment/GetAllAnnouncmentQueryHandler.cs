using Application.ResultPattern;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.AnnouncmentFeature.GetAllAnnouncment;

public class GetAllAnnouncmentQueryHandler(IAnnouncementDal announcementDal) : IRequestHandler<GetAllAnnouncmentQuery, DataResult<List<GetAllAnnouncmentQueryResponse>>>
{
    public async Task<DataResult<List<GetAllAnnouncmentQueryResponse>>> Handle(GetAllAnnouncmentQuery request, CancellationToken cancellationToken)
    {
        var result = await announcementDal.GetAllAsync();
        List<GetAllAnnouncmentQueryResponse> response = result.Adapt<List<GetAllAnnouncmentQueryResponse>>();
        return DataResult<List<GetAllAnnouncmentQueryResponse>>.Succeed(response, "işlem başarılı", response.Count());
    }
}