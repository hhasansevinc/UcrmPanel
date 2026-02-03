using Application.Helpers.AppLicence;
using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using MediatR;

namespace Application.Features.LicenceFeature.GenerateLicenceKey;

public class GenerateLicenceKeyCommandHandler(ILicenceKeyDal licenceKeyDal, IUnitOfWork unitOfWork , ILicenceSaleDal licenceSaleDal, LicenceKeyHelper licenceKeyHelper) : IRequestHandler<GenerateLicenceKeyCommand, Result>
{
    public async Task<Result> Handle(GenerateLicenceKeyCommand request, CancellationToken cancellationToken)
    {
        List<LicenceKey> licenceKeys = await licenceKeyHelper.CreateLicenceKeys(request.LicenceId ,request.DistributorId , request.CreatingLicenceCount);

        LicenceSale licenceSale = new()
        {
            InvoiceNumber = request.InvoiceNumber,
            SaleDate = DateTime.Now,
            SaleDiscountRate = 0,
            LicenceSaleStep = LicenceSaleSteps.Successful,
            PaymentMethod = PaymentMethod.BankTransfer,
            InvoiceId = request.InvoiceId,
        };
        await licenceSaleDal.AddAsync(licenceSale);
        await unitOfWork.SaveChangesAsync();
        foreach (var item in licenceKeys)
        {
            item.SaleId = licenceSale.Id;
        }
        await licenceKeyDal.AddRangeAsync(licenceKeys);
        await unitOfWork.SaveChangesAsync();
        return Result.Succeed();
    }
}

