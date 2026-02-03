namespace Infrastructure.Configurations;

public class SmsConfigDto
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Header { get; set; }
    public string Validity { get; set; }
    public string PostUrl { get; set; }
    public string CreditUrl { get; set; }
}
