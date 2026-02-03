using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.DistributorFeature.SetDistributorInvoiceInfo
{
    public class SetDistributorInvoiceInfoCommandHandler(IInvoiceInfoDal invoiceInfoDal , IUnitOfWork unitOfWork) : IRequestHandler<SetDistributorInvoiceInfoCommand, Result>
    {
        public async Task<Result> Handle(SetDistributorInvoiceInfoCommand request, CancellationToken cancellationToken)
        {
            if (request.Id <= 0)
            {
                var dbdata = await invoiceInfoDal.FindAsync(x=>x.Id == request.Id && x.DistributorId == request.DistributorId);
                if (dbdata == null)
                    return Result.Failure("Fatura bilgisi bulunamadı");

                dbdata = request.Adapt<InvoiceInfo>();
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return Result.Succeed("Fatura bilgilerini güncelleme işlemi başarılı");
            }
            InvoiceInfo invoiceInfo = request.Adapt<InvoiceInfo>();
            await invoiceInfoDal.AddAsync(invoiceInfo, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Succeed("Fatura bilgisi ekleme işlem başarılı");
        }
    }


}
