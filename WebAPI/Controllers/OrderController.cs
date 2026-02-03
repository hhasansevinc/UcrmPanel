using Application.BasketFeature.DeleteBasketItem;
using Application.Features.OrderFeature.CreateOrder;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;


public class OrderController(ISender sender) : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderCommand command, CancellationToken cancellationToken) => CreateResponse(await sender.Send(command, cancellationToken));

}
