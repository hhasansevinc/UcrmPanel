using Application.ResultPattern;
using Domain.Enums;
using Domain.Repositories;
using MediatR;

namespace Application.Features.PaymentFeature.CheckPaymentStatus
{
    public class CheckPaymentStatusCommandHandler(ILicenceSaleDal licenceSaleDal) : IRequestHandler<CheckPaymentStatusCommand, Result>
    {
        public async Task<Result> Handle(CheckPaymentStatusCommand request, CancellationToken cancellationToken)
        {
            bool result = await licenceSaleDal.AnyAsync(x => x.MerchantOrderId == request.MerchanOrderId && x.LicenceSaleStep == LicenceSaleSteps.Successful);
            if (result)
                return Result.Succeed();
            return Result.Failure();
        }
    }
}
