using System.Net;
using Application.ResultPattern;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.AnnouncmentFeature.GetAnnouncmentListForCrm;

public class AnnouncmentListForCrmQueryHandler(IAnnouncementDal announcementDal) : IRequestHandler<AnnouncmentListForCrmQuery, DataResult<List<AnnouncmentListForCrmQueryResponse>>>
{
    public  async Task<DataResult<List<AnnouncmentListForCrmQueryResponse>>> Handle(AnnouncmentListForCrmQuery request, CancellationToken cancellationToken)
    {
        var result = await announcementDal.GetWhere(x => x.PublicationDate <= DateTime.Now && x.Status == true);
        if(result.Count == 0) return DataResult<List<AnnouncmentListForCrmQueryResponse>>.Failure("Yayınlanmış duyuru bulunamadı", HttpStatusCode.Accepted);
        List<AnnouncmentListForCrmQueryResponse> response = result.Adapt<List<AnnouncmentListForCrmQueryResponse>>();
        return DataResult<List<AnnouncmentListForCrmQueryResponse>>.Succeed(response, "işlem başarılı", response.Count());
    }
}
