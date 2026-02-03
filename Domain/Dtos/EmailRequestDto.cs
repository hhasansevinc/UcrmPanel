namespace Domain.Dtos;

public class EmailRequestDto
{
    public string SenderMailAdress { get; set; }
    public string SenderPassword { get; set; }
    public string SenderMailUserName { get; set; }
    public string Smtp { get; set; }
    public int Port { get; set; }
    public bool Ssl { get; set; }
    public string TargetMailAdress { get; set; }
    public string Subject { get; set; }
    public string MailSignature { get; set; }
    public string MailBody { get; set; }
    public string[] CcMails { get; set; }
    public string[] BccMails { get; set; }
    public byte[] AttachmentFile { get; set; }
}

public class EmailRequestByDefaultSettingDto
{
    public string TargetMailAdress { get; set; }
    public string Subject { get; set; }
    public string MailSignature { get; set; }
    public string MailBody { get; set; }
    public string[] CcMails { get; set; }
    public string[] BccMails { get; set; }
    public byte[] AttachmentFile { get; set; }
}

