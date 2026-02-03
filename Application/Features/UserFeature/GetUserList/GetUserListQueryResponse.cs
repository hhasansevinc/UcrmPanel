namespace Application.Features.UserFeature.GetUserList;

public class GetUserListQueryResponse
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public int DistributorId { get; set; }
    public string FullName => string.Join(" ", Name, Surname);
    public string PhoneNumber { get; set; } = string.Empty;
    public string DistributorName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
