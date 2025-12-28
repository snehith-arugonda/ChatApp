using ChatApp.Application.Common;
using ChatApp.Application.DTOs;
using ChatApp.Domain.Entities;

namespace ChatApp.Application.Interfaces;

public interface IMessageService
{
    public IEnumerable<ResponseMessageDto> GetMessagesByChatRoom(Guid chatroomId, PaginationQuery query);
    public Task<Guid> SaveDirectMessage(Guid senderId, Guid receiverId, string message);
    public Task<ResponseMessageDto> AddMessageAsync(Guid chatRoomId, Guid userId, PostMessageDto postMessage);
    public Message EditMessage(Guid messageId, PostMessageDto postMessage);
    public void DeleteMessage(Guid chatroomId, Guid messageId);
}