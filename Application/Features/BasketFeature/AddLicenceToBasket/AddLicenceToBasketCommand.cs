using Application.ResultPattern;
using MediatR;

namespace Application.BasketFeature.AddLicenceToBasket;

public sealed record AddLicenceToBasketCommand(int LicenceId , int Quantity , int MemberId , string Description , int UserId) : IRequest<Result>;
