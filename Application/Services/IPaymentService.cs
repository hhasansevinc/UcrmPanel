using Application.ResultPattern;
using Domain.Dtos;
using Microsoft.AspNetCore.Components;

namespace Application.Services;

public interface IPaymentService
{
    Task<DataResult<MarkupString>> MakePayment(PaymentRequestDto dto);
    Task<Result> MakeProvisionComplete(ProvisionRequestDto dto);
    Task<Result> SendCompletedMailAsync();
}
