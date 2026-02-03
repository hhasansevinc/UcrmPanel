using Domain.Abstract;

namespace Domain.Entities;

public class MailParameter : BaseEntity
{
    public string ParameterName { get; set; } = string.Empty;
    public string Smtp { get; set; } = string.Empty;
    public int Port { get; set; }
    public bool Ssl { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string MailUserName { get; set; } = string.Empty;
    public int DistributorId { get; set; }
    public Distributor Distributor { get; set; }

}
