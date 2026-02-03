using Application.ResultPattern;
using Application.Services;
using Domain.Abstract;
using Domain.Repositories;
using MediatR;

namespace Application.Features.DistributorFeature.SetDefaultDistributorInvoice;

public class SetDefaultDistributorInvoiceCommandHandler(IInvoiceInfoDal invoiceInfoDal, ICurrentUserService currentUserService, IUnitOfWork unitOfWork) : IRequestHandler<SetDefaultDistributorInvoiceCommand, Result>
{
    public async Task<Result> Handle(SetDefaultDistributorInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await invoiceInfoDal.FindAsync(x => x.Id == request.InvoiceId && x.DistributorId == currentUserService.DistributorId);
        if (invoice == null)
        {
            return Result.Failure("Fatura Bilgisi bulunamadı, Lütfen daha sonra tekrar deneyin");
        }

        var otherInvoice = await invoiceInfoDal.FindAsync(x => x.DistributorId == currentUserService.DistributorId && x.IsDefaultInfo == true);
        otherInvoice.IsDefaultInfo = false;
        invoice.IsDefaultInfo = true;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Succeed("işlem başarılı");
    }
}
