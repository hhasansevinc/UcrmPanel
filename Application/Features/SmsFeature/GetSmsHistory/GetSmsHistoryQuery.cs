using Application.ResultPattern;
using MediatR;

namespace Application.Features.SmsFeature.GetSmsHistory;

public sealed record GetSmsHistoryQuery() : IRequest<DataResult<List<GetSmsHistoryQueryResponse>>>;
