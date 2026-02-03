using Application.ResultPattern;
using MediatR;

namespace Application.Features.PaymentFeature.PaymentConfirmation;

public record PaymentConfirmationCommand(int MemberId, decimal Price,
                                         string ClientIp, int Amount,
                                         string CardNumber, string CardHolderName,
                                         string CardExpireMonth, string CardExpireYear,
                                         int Cvv,int InstallmentCount, int MemberNumber , int InvoiceId) : IRequest<DataResult<PaymentConfirmationCommandResponse>>;
