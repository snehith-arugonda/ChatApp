using ChatApp.Application.DTOs;
using ChatApp.Domain.Entities;

namespace ChatApp.Application.Interfaces;

public interface IChatRoomService
{
    public IQueryable<ChatRoomDto> GetChatRooms(Guid userId);
    public Task DeleteChatRoom(Guid chatRoomId, Guid userId);
    public Task<ChatRoomDto> CreateDirectChatRoom(Guid senderId, Guid receiverId);
    public Task<ChatRoomDto> CreateGroupChatRoom(Guid userId, ChatRoomDto chatRoom);
    public ChatRoomDto? GetChatRoomById(Guid chatroomId);
    public Task<ChatRoomDto> EditChatRoom(Guid chatId, ChatRoomDto chatRoom);
}