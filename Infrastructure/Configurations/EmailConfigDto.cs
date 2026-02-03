namespace Infrastructure.Configurations;

public class EmailConfigDto
{
    public string Smtp { get; set; }
    public int Port { get; set; }
    public bool Ssl { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string MailUserName { get; set; }
}
