namespace ChatApp.Application.DTOs;

public class ChatRoomMemberDto
{
    public Guid UserId { get; set; }
    public string UserName { get; set; }
    public bool IsAdmin { get; set; }
}