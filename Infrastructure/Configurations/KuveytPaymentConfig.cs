using Application.Helpers.Kuveyt;

namespace Infrastructure.Configurations;

public class KuveytPaymentConfig : IKuveytPaymentConfiguration
{
    public string ApiPayUrl { get; set; }
    public string ApiAppRovalUrl { get; set; }
    public string APIVersion { get; set; }
    public string OkUrl { get; set; }
    public string FailUrl { get; set; }
    public string CardType { get; set; }
    public string BatchID { get; set; }
    public string TransactionType { get; set; }
    public string InstallmentCount { get; set; }
    public string CurrencyCode { get; set; }
    public string TransactionSecurity { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string CustomerId { get; set; }
    public string MerchantId { get; set; }
}
