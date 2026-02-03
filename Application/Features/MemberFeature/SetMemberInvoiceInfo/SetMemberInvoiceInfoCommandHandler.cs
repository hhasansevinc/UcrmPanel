using Application.ResultPattern;
using Domain.Abstract;
using Domain.Entities;
using Domain.Repositories;
using Mapster;
using MediatR;

namespace Application.Features.MemberFeature.SetMemberInvoiceInfo;

public class SetMemberInvoiceInfoCommandHandler(IInvoiceInfoDal invoiceInfoDal, IUnitOfWork unitOfWork) : IRequestHandler<SetMemberInvoiceInfoCommand, Result>
{
    public async Task<Result> Handle(SetMemberInvoiceInfoCommand request, CancellationToken cancellationToken)
    {
        if (request.Id > 0)
        {
            var dbdata = await invoiceInfoDal.FindAsync(x => x.Id == request.Id && x.MemberId == request.MemberId);
            if (dbdata == null)
                return Result.Failure("Fatura bilgisi bulunamadı");
            var allinvoice = await invoiceInfoDal.GetWhere(x => x.MemberId == dbdata.MemberId && x.IsDefaultInfo == true);
           allinvoice.ForEach(x=>x.)
            await unitOfWork.SaveChangesAsync(cancellationToken);
            request.Adapt(dbdata);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Succeed("Fatura bilgilerini güncelleme işlemi başarılı");
        }

        InvoiceInfo invoiceInfo = request.Adapt<InvoiceInfo>();
        await invoiceInfoDal.AddAsync(invoiceInfo, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Succeed($"{invoiceInfo.Id}");
    }
}
