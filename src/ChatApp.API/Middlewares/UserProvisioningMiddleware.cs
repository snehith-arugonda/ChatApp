using System.Security.Claims;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.API.Middlewares;

public class UserProvisioningMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context, ChatAppDbContext db)
    {
        try
        {
            var sub = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (sub == null)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            var user = await db.Users.FirstOrDefaultAsync(u => u.UserId.ToString() == sub);
            var userName = context.User.FindFirst("preferred_username")?.Value;
            var email = context.User.FindFirstValue(ClaimTypes.Email);
            if (userName != null && email != null && user == null)
            {
                user = new User
                {
                    UserId = Guid.Parse(sub),
                    Name = userName,
                    Email = email
                };

                db.Users.Add(user);
                await db.SaveChangesAsync();
            }

            await next(context);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        }
    }
}
