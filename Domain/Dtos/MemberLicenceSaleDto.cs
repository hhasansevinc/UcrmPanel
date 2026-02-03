using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos
{
    public class MemberLicenceSaleDto
    {
        public int SaleId { get; set; }
        public int DistributorId { get; set; }
        public string SaleDate { get; set; }
        public string DistributorName { get; set; }
        public decimal DiscountRate { get; set; }
        public decimal TotalRawPrice { get; set; }
        public decimal TotalDiscountedPrice { get; set; }
    }
}
