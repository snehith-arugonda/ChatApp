namespace ChatApp.Domain.Entities;

public class Message
{
    public Guid MessageId { get; set; }
    public string? MessageType { get; set; }
    public string? MessageContent { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public Guid SenderId { get; set; }
    public User Sender { get; set; }
    public Guid ChatRoomId { get; set; }
    public ChatRoom ChatRoom { get; set; }
    public ICollection<MessageReadReceipt> MessageReadReceipts { get; set; }
    public ICollection<MessageAttachment> MessageAttachments { get; set; }
}