using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos.LicenceDtos
{
    public class LicencePriceDto
    {
        public decimal MemberPrice { get; set; }
        public decimal DistributorPrice { get; set; }
    }
}
