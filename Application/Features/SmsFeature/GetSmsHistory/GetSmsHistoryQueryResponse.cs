namespace Application.Features.SmsFeature.GetSmsHistory
{
    public class GetSmsHistoryQueryResponse
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        public string MessageContent { get; set; }
        public DateTimeOffset SendDate { get; set; }

    }
}
