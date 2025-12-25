using ChatApp.Application.DTOs;
using ChatApp.Domain.Entities;

namespace ChatApp.Application.Interfaces;

public interface IChatMemberService
{
    public ChatRoomMember AddChatMember(Guid chatRoomId, ChatRoomMemberDto chatMember);
    public void RemoveChatMember(Guid chatRoomId, Guid userId);
    public IQueryable<ChatRoomMember> GetChatMembers(Guid chatRoomId);
}