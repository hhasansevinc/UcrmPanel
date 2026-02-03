using Application.ResultPattern;
using Application.Services;
using MediatR;

namespace Application.Features.SmsFeature.GetRemainingCreditCount
{
    public sealed record GetRemainingCreditCountQuery() : IRequest<DataResult<int>>;


    public class GetRemainingCreditCountQueryHandler(ISmsService smsService) : IRequestHandler<GetRemainingCreditCountQuery, DataResult<int>>
    {
        public async Task<DataResult<int>> Handle(GetRemainingCreditCountQuery request, CancellationToken cancellationToken)
        {
            int result = await smsService.GetRemainingCreditCount();
            return DataResult<int>.Succeed(result);
        }
    }
}
