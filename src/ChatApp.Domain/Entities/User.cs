namespace ChatApp.Domain.Entities;

public class User
{
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string? ProfilePicture { get; set; }
    public ICollection<ChatRoomMember> ChatRoomMembers { get; set; }
    public ICollection<Message> Messages { get; set; }
}