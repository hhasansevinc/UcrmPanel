namespace Domain.Abstract;

public interface IRoleRestrictedRequest
{
    string[] RequiredRoles { get; }
}
