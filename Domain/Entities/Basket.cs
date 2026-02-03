using Domain.Abstract;
namespace Domain.Entities;

public class Basket : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; }
}
