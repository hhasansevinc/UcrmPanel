using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Repositories;
using Persistance.Context;

namespace Persistance.EfRepository
{
    public class EfSmsLogDal : Repository<SmsLog>, ISmsLogDal
    {
        public EfSmsLogDal(EfContext context) : base(context)
        {
        }

    }
}
