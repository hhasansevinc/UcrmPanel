using Domain.Abstract;

namespace Domain.Entities;

public class Agent : BaseEntity
{
    public string Version { get; set; }
    public string Name { get; set; }
    public string FileUrl { get; set; }
    public DateTime? PublicatedDate { get; set; }
    public int IntegratedProgram { get; set; }
    public bool IsCurrentAgent { get; set; }
}
