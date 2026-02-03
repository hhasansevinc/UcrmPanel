using Domain.Abstract;
namespace Domain.Entities;

public class Announcement : BaseEntity
{
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime PublicationDate { get; set; }

}
