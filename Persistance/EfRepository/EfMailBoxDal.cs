using Domain.Entities;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.EfRepository
{
    public class EfMailBoxDal : Repository<MailBox>, IMailBoxDal
    {
        public EfMailBoxDal(EfContext _context) : base(_context)
        {
        }

        public async Task<List<MailBox>> GetMailBoxListWithAttachmentsAsync(int MailParameterId, CancellationToken cancellationToken = default)
        {
            return await context.Set<MailBox>()
                .Include(m => m.Attachments)
                .Where(m => m.MailParamId == MailParameterId)
                .OrderByDescending(x=>x.MailDate)
                .ToListAsync(cancellationToken);
   
        }
    }
}
