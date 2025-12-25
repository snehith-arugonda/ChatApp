namespace ChatApp.Domain.Entities;

public class MessageReadReceipt
{
    public Guid MessageId { get; set; }
    public Message Message { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public DateTime ReadTime { get; set; }
}