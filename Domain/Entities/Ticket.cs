using Domain.Abstract;

namespace Domain.Entities;

public class Ticket : BaseEntity
{
    public int UserId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string ContactInfo { get; set; }
    public string UserName { get; set; }
    public int MemberId { get; set; }
    public bool IsAnswered { get; set; }
    public string InteractionNotes { get; set; }
    public Member Member { get; set; }
}
