namespace Domain.Dtos;

public class PaymentRequestDto
{
    public string CardNumber { get; set; }
    public string CardHolderName { get; set; }
    public string CardExpireMonth { get; set; }
    public string CardExpireYear { get; set; }
    public int Cvv { get; set; }
    public string AddrCity { get; set; }
    public string AddrLine1 { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public int PostCode { get; set; }
    public decimal Price { get; set; }
    public int Amount { get; set; }
    public int InstallmentCount { get; set; }
    public string MerchantOrderId { get; set; }
    public string ClientIp { get; set; }
    public string HashData { get; set; }
}
