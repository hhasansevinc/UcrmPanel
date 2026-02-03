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
    public class EfMottoDal : Repository<Motto>, IMottoDal
    {
        public EfMottoDal(EfContext _context) : base(_context)
        {
        }


    }
}
