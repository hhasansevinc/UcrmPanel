namespace Application.Features.TicketFeature.GetMemberUserTicketList
{
    public class GetMemberUserTicketListQueryResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ContactInfo { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string MemberNumber { get; set; } = string.Empty;
        public bool IsAnswered { get; set; }
    }


}
