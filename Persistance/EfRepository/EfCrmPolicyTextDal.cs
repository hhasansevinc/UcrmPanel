using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.EfRepository
{
    public class EfCrmPolicyTextDal : Repository<CrmPolicyText>, ICrmPolicyTextDal
    {
        public EfCrmPolicyTextDal(EfContext _context) : base(_context)
        {
        }
    }
}
