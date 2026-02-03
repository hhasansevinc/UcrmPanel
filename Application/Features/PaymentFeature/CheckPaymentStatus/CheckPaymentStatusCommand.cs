using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.ResultPattern;
using MediatR;

namespace Application.Features.PaymentFeature.CheckPaymentStatus
{
    public sealed record CheckPaymentStatusCommand(string MerchanOrderId) : IRequest<Result>;
}
