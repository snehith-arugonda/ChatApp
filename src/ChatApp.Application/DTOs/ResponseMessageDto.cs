namespace ChatApp.Application.DTOs;

public class ResponseMessageDto
{
    public Guid MessageId { get; set; }
    public string? MessageContent { get; set; }
    public string? Sender {get; set;}
    public List<string> Attachments { get; set; } = [];
    public DateTime MessageDate { get; set; }
}