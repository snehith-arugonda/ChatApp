using System.Security.Claims;
using static System.Guid;

namespace ChatApp.API.Authorization;

public class UserContext(IHttpContextAccessor accessor) : IUserContext
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public Guid? UserId
    {
        get
        {
            var raw = User?.FindFirstValue("sub")
                      ?? User?.FindFirstValue(ClaimTypes.NameIdentifier);

            return TryParse(raw, out var guid) ? guid : null;
        }
    }

    public string? UserName =>
        User?.FindFirstValue("preferred_username")
        ?? User?.FindFirstValue(ClaimTypes.Name);

    public string? Email =>
        User?.FindFirstValue("email");

    public IEnumerable<string> Roles =>
        User?.Claims
            .Where(c => c.Type == ClaimTypes.Role || c.Type == "role" || c.Type == "roles")
            .Select(c => c.Value)
        ?? [];

    public bool IsInRole(string role) => Roles.Contains(role);
}