using Domain.Abstract;

namespace Domain.Entities;

public class CrmPolicyText : BaseEntity
{
    public string Title { get; set; }
    public string Content { get; set; }
    public string DocumentUrl { get; set; }
}
