using Microsoft.AspNetCore.SignalR;

namespace ChatApp.API.Authorization;

public class EmailUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.User?.FindFirst("email")?.Value;
    }
}