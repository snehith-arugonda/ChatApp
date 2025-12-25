namespace ChatApp.Domain.Entities;

public class ChatRoomMember
{
    public Guid ChatRoomId { get; set; }
    public Guid UserId { get; set; }
    public ChatRoom ChatRoom { get; set; }
    public User User { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsAdmin { get; set; }
}