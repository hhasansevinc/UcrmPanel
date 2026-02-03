namespace Domain.Entities;

public class SmsLog
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; }
    public string MessageContent { get; set; }
    public string ResponseCode { get; set; }
    public string ResponseNumber { get; set; }
    public DateTimeOffset SendDate { get; set; }
}
