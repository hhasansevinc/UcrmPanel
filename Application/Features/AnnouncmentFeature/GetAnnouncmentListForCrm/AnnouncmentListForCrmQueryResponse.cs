namespace Application.Features.AnnouncmentFeature.GetAnnouncmentListForCrm;

public sealed class AnnouncmentListForCrmQueryResponse
{
    public string Title { get; set; } = default!;
    public string Content { get; set; } = default!;
    public DateTime PublicationDate { get; set; }
}
