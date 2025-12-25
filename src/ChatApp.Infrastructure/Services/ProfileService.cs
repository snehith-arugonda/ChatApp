using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.Data;

namespace ChatApp.Infrastructure.Services;

public class ProfileService(ChatAppDbContext dbContext) : IProfileService
{
    public User GetProfile(Guid userId)
    {
        var user = dbContext.Users.FirstOrDefault(x => x.UserId == userId);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        
        return user;
    }

    public User EditProfile(User user)
    {
        throw new NotImplementedException();
    }

    public void ChangeStatus(short status)
    {
        throw new NotImplementedException();
    }
}