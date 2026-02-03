namespace Application.Features.MemberFeature.GetMemberPaymentHistory;

public class GetMemberPaymentHistoryQueryResponse
{
    public int SaleId { get; set; }
    public int DistributorId { get; set; }
    public string SaleDate { get; set; }
    public string DistributorName { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal TotalRawPrice { get; set; }
    public decimal TotalDiscountedPrice { get; set; }
}
