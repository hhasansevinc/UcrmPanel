namespace Application.Features.TicketFeature.GetAllTicket;

public class GetAllTicketQueryResponse
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int DistributorId { get; set; }
    public int MemberNumber { get; set; }
    public string MemberName { get; set; }
    public string DistributorName { get; set; }
    public string UserName { get; set; }
    public string ContactInfo { get; set; }
    public string Title { get; set; }
    public bool IsAnswered { get; set; }
    public bool Status { get; set; }
    public string InteractionNotes { get; set; }
    public DateTimeOffset CreatedDate { get; set; }
}
