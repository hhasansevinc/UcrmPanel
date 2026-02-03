using Domain.Abstract;
using Domain.Enums;

namespace Domain.Entities
{
    public class LicenceSale : BaseEntity
    {
        public string? InvoiceNumber { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal SaleDiscountRate { get; set; }
        public LicenceSaleSteps LicenceSaleStep { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string MerchantOrderId { get; set; }
        public string HashData { get; set; }
        public int InvoiceId { get; set; }
        public InvoiceInfo Invoice { get; set; }
    }
}
