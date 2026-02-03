namespace Application.BasketFeature.GetMemberBasket;

public class GetMemberBasketQueryResponse
{
    public int BasketItemId { get; set; }
    public string LicenceName { get; set; }
    public string LicenceCode { get; set; }
    public string Description { get; set; }
    public int LicenceQuantity { get; set; }
    public int LicencePeriodeDay { get; set; }
    public int LicenceId { get; set; }
    public int UserId { get; set; }
    public decimal TotalAmount { get; set; }
}
