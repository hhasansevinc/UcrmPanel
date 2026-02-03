using Application.ResultPattern;
using MediatR;

namespace Application.Features.MottoFeature.GetMotto;

public sealed record GetMottoQuery() : IRequest<DataResult<GetMottoQueryResponse>>;
