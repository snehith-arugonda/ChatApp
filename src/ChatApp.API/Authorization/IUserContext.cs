namespace ChatApp.API.Authorization;

public interface IUserContext
{
    Guid? UserId { get; }
    string? UserName { get; }
    string? Email { get; }
    IEnumerable<string> Roles { get; }
    bool IsInRole(string role);
}