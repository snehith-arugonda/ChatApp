using ChatApp.Domain;
using ChatApp.Domain.Entities;

namespace ChatApp.Application.Interfaces;

public interface IProfileService
{
    public User GetProfile(Guid userId);
    public User EditProfile(User user);
    public void ChangeStatus(short status);
}