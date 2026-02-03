using Domain.Dtos.LicenceDtos;
using Domain.Entities;
using Domain.Enums;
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
    public class EfLicencePriceDal : Repository<LicencePrice>, ILicencePriceDal
    {
        public EfLicencePriceDal(EfContext _context) : base(_context)
        {
        }

        public async Task<LicencePriceDto> GetLicencePriceByDate(int LicenceId, DateTime dateTime)
        {
             var prices = await context.Set<LicencePrice>().AsNoTracking()
                                       .Where(lp => lp.LicenceId == LicenceId &&
                                                    lp.StartDate <= dateTime &&
                                                    (lp.EndDate == null || lp.EndDate >= dateTime))
                                       .OrderByDescending(lp => lp.StartDate)
                                       .ToListAsync();

            decimal memberPrice = prices.First(lp => lp.PriceType == PriceType.Customer).NetPrice;
            decimal distributorPrice = prices.First(lp => lp.PriceType == PriceType.Distributor).NetPrice;


            return new LicencePriceDto
            {
                MemberPrice = memberPrice,
                DistributorPrice = distributorPrice
            };
        }
    }
}
