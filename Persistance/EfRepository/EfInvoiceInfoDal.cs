using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository;

internal class EfInvoiceInfoDal : Repository<InvoiceInfo>, IInvoiceInfoDal
{
    public EfInvoiceInfoDal(EfContext _context) : base(_context)
    {
    }
}
