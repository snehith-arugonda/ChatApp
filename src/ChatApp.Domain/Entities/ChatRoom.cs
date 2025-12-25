namespace ChatApp.Domain.Entities;

public class ChatRoom
{
    public Guid ChatRoomId { get; set; }
    public string ChatRoomName { get; set; }
    public string? GroupDescription { get; set; }
    public string? GroupProfilePicture { get; set; }
    public ChatType ChatType { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastMessageAt { get; set; }
    public ICollection<ChatRoomMember> Members { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}

public enum ChatType
{
    Direct,
    Group
}