using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Dtos.HtmlModelDtos
{
    public class PaymentReceiptItemDto
    {
        public string StockCode { get; set; } 
        public string Description { get; set; } 
        public decimal UnitPrice { get; set; } // 240.00
        public int Quantity { get; set; } // 1
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
