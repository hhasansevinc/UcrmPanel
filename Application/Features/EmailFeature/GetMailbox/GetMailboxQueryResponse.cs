namespace Application.Features.EmailFeature.GetMailInbox;

public class GetMailboxQueryResponse
{
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string Cc { get; set; } = string.Empty;
    public string Bcc { get; set; } = string.Empty;
    public DateTime MailDate { get; set; }
    public bool IsSuccess { get; set; }
    public List<GetMailBoxAttchment> Attchments { get; set; }
}
public class GetMailBoxAttchment
{
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public string MimeType { get; set; }
}