namespace Application.Helpers.Kuveyt;

public interface IKuveytPaymentConfiguration
{
    public string ApiPayUrl { get;}
    public string ApiAppRovalUrl { get;}
    public string APIVersion { get;}
    public string OkUrl { get;}
    public string FailUrl { get;}
    public string CardType { get;}
    public string BatchID { get;}
    public string TransactionType { get;}
    public string InstallmentCount { get;}
    public string CurrencyCode { get;}
    public string TransactionSecurity { get;}
    public string UserName { get;}
    public string Password { get;}
    public string CustomerId { get;}
    public string MerchantId { get;}
}
