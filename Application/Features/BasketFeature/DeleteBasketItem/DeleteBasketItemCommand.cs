using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.ResultPattern;
using MediatR;

namespace Application.BasketFeature.DeleteBasketItem;

public sealed record DeleteBasketItemCommand(int BasketItemId, int LicenceQuantity) : IRequest<Result>;
