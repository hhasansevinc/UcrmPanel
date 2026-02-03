using Application.ResultPattern;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.SmsFeature.GetSmsHistory;

public class GetSmsHistoryQueryHandler(ISmsLogDal smsLogDal) : IRequestHandler<GetSmsHistoryQuery, DataResult<List<GetSmsHistoryQueryResponse>>>
{
    public async Task<DataResult<List<GetSmsHistoryQueryResponse>>> Handle(GetSmsHistoryQuery request, CancellationToken cancellationToken)
    {
        var result = await smsLogDal.GetAllAsync();
        List<GetSmsHistoryQueryResponse> respons = result.Adapt<List<GetSmsHistoryQueryResponse>>();
        return DataResult < List < GetSmsHistoryQueryResponse >>.Succeed(respons , "işlem başarılı", respons.Count());
    }
}
