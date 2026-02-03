using Application.ResultPattern;
using MediatR;

namespace Application.BasketFeature.GetMemberBasket;

public sealed record GetMemberBasketQuery(int MemberId) : IRequest<DataResult<List<GetMemberBasketQueryResponse>>>;
