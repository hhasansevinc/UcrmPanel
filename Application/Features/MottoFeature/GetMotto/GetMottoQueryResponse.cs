namespace Application.Features.MottoFeature.GetMotto;

public class GetMottoQueryResponse
{
    public string Quotes { get; set; }
    public string Writer { get; set; }
    public DateTime NowDate { get; set; } = DateTime.Now;
}
