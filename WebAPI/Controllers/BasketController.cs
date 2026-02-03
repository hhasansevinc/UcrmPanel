using Application.BasketFeature.AddLicenceToBasket;
using Application.BasketFeature.DeleteBasketItem;
using Application.BasketFeature.GetMemberBasket;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

public class BasketController(ISender sender) : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> AddLicenceToBasket(AddLicenceToBasketCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> GetMemberBasket(GetMemberBasketQuery query, CancellationToken cancellationToken) => CreateResponse(await sender.Send(query, cancellationToken));
    [HttpPost]
    public async Task<IActionResult> DeleteBasketItem(DeleteBasketItemCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));


}
