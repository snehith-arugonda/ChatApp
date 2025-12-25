using System.ComponentModel.DataAnnotations;

namespace ChatApp.Application.DTOs;

public class ChatRoomDto
{
    public Guid ChatRoomId { get; set; }
    public string? ChatRoomName { get; set; }
    public string? ChatType { get; set; }
    public string? GroupDescription { get; set; }
    public string? GroupProfilePicture { get; set; }
    public ICollection<ChatRoomMemberDto> Members { get; set; } = [];
}