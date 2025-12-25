using ChatApp.Application.DTOs;
using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Services;

public class ChatMemberService(ChatAppDbContext dbContext) : IChatMemberService
{
    public ChatRoomMember AddChatMember(Guid chatRoomId, ChatRoomMemberDto chatRoomMember)
    {
        try
        {
            var chatRoom = dbContext.ChatRooms.AsNoTracking().FirstOrDefault(x => x.ChatRoomId == chatRoomId);
            if (chatRoom == null)
            {
                throw new NotFoundException("Chat room not found");
            }

            var user = dbContext.Users.AsNoTracking().FirstOrDefault(x => x.UserId == chatRoomMember.UserId);
            if (user == null)
            {
                throw new NotFoundException("User not found");
            }

            var chatMember = new ChatRoomMember()
            {
                ChatRoomId = chatRoom.ChatRoomId,
                UserId = chatRoomMember.UserId,
                IsAdmin = chatRoomMember.IsAdmin
            };

            dbContext.ChatRoomMembers.Add(chatMember);
            dbContext.SaveChanges();
            return chatMember;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public void RemoveChatMember(Guid chatRoomId, Guid userId)
    {
        try
        {
            var chatRoomMember = dbContext.ChatRoomMembers
                .FirstOrDefault(x => x.ChatRoomId == chatRoomId && x.UserId == userId);
            if (chatRoomMember == null)
            {
                throw new NotFoundException("Chat room member not found");
            }

            dbContext.ChatRoomMembers.Remove(chatRoomMember);
            dbContext.SaveChanges();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }

    public IQueryable<ChatRoomMember> GetChatMembers(Guid chatRoomId)
    {
        return dbContext.ChatRoomMembers
            .Where(x => x.ChatRoomId == chatRoomId).AsNoTracking();
    }
}