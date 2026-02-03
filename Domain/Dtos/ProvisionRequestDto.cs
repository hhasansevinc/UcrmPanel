namespace Domain.Dtos;

public class ProvisionRequestDto
{
    public string HashData { get; set; }
    public string Amount { get; set; }
    public string MerchantOrderId { get; set; }
    public string MdKey { get; set; }
}
