using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos
{
    public class ThreeDXmlResponseDto
    {
        public string ResponseCode { get; set; }
        public string Md { get; set; }
        public string Amount { get; set; }
        public string MerchantOrderId { get; set; }
    }


    public class ProvisionXmlResponseDto
    {
        public string ResponseCode { get; set; }
        public string RrnNumber { get; set; }
        public string StanNumber { get; set; }
        public string ProvisionNumber { get; set; }
    }
}
