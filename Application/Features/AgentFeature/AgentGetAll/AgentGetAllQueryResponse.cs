namespace Application.Features.AgentFeature.AgentGetAll;

public sealed class AgentGetAllQueryResponse
{
    public int Id { get; set; }
    public string Version { get; set; }
    public string Name { get; set; }
    public string FileUrl { get; set; }
    public DateTime? PublicatedDate { get; set; }
    public int IntegratedProgram { get; set; }
    public bool IsCurrentAgent { get; set; }
}
