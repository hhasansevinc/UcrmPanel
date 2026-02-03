using Application.ResultPattern;
using Domain.Enums;
using MediatR;

namespace Application.Features.OrderFeature.CreateOrder;

public sealed record CreateOrderCommand(int DistributorId ,
                                        int PaymentDueDayCount ,
                                        int ResponsibilityCenter ,
                                        decimal TotalAmount,
                                        PaymentMethod PaymentMethod,
                                        List<CreateOrderItem> CreateOrderItems): IRequest<Result>;
public record CreateOrderItem(int LicenceId, 
                             decimal Price,
                             int Quantity,
                             decimal TotalAmount,
                             string Note);
