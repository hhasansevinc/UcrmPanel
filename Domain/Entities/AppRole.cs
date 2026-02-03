using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class AppRole : IdentityRole<int>
{
    public string Description { get; set; }
    public string RoleCode { get; set; } = string.Empty;

}
