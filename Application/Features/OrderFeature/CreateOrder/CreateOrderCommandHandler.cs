using Application.Helpers.AppLicence;
using Application.ResultPattern;
using Application.Services;
using Domain.Abstract;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using MediatR;

namespace Application.Features.OrderFeature.CreateOrder;

public class CreateOrderCommandHandler(IOrderDal orderDal,IEmailService emailService, ILicenceKeyDal licenceKeyDal, IOrderItemDal orderItemDal, ILicenceSaleDal licenceSaleDal, IUnitOfWork unitOfWork, LicenceKeyHelper licenceKeyHelper, ICurrentUserService currentUserService) : IRequestHandler<CreateOrderCommand, Result>
{
    public async Task<Result> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        Order order = new()
        {
            ConfirmedUserId = currentUserService.UserId ?? 0,
            OrderStep = OrderStep.Pending,
            DistributorId = request.DistributorId,
            TotalAmount = request.TotalAmount,
            PaymentDueDayCount = request.PaymentDueDayCount,
            ResponsibilityCenter = request.ResponsibilityCenter,
            SerialNumber = "AP",
            OrderNumber = await orderDal.GetAvailableOrderNumber(),
        };
        await orderDal.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        List<OrderItem> orderItems = request.CreateOrderItems.Select((item, index) => new OrderItem
        {
            OrderId = order.Id,
            LicenceId = item.LicenceId,
            Price = item.Price,
            Quantity = item.Quantity,
            TotalAmount = item.TotalAmount,
            Note = item.Note,
            RowNumber = index
        }).ToList();

        await orderItemDal.AddRangeAsync(orderItems, cancellationToken);   
        order.OrderStep = OrderStep.Completed;
     
        LicenceSale licenceSale = new()
        {
            InvoiceNumber = string.Join("" , order.SerialNumber , order.OrderNumber),
            SaleDate = DateTime.Now,
            SaleDiscountRate = 0,
            LicenceSaleStep = LicenceSaleSteps.Successful,
            PaymentMethod = request.PaymentMethod,
        };
        await licenceSaleDal.AddAsync(licenceSale);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        List<LicenceKey> licenceKeys = new();
        foreach(var item in orderItems)
        {
            licenceKeys.AddRange(await licenceKeyHelper.CreateLicenceKeys(item.LicenceId, order.DistributorId, item.Quantity));
        }
        licenceKeys.ForEach(key => key.SaleId = licenceSale.Id);
        await licenceKeyDal.AddRangeAsync(licenceKeys);
        await emailService.SendOrderCompletedMailToDistributor(request.DistributorId, licenceSale.InvoiceNumber);
        return Result.Succeed("İşlem tamamlandı");
    }
}
