using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class AppUser : IdentityUser<int>
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public int DistributorId { get; set; }
    public Distributor Distributor { get; set; }
    public string? FullName => string.Join(" ", Name, Surname);
}
