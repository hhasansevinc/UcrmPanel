namespace Application.Features.AnnouncmentFeature.GetAllAnnouncment;

public class GetAllAnnouncmentQueryResponse
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime PublicationDate { get; set; }
    public bool Status { get; set; }
}
