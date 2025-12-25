using ChatApp.Application.DTOs;
using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Services;

public class ChatRoomService(ChatAppDbContext dbContext) : IChatRoomService
{
    public IQueryable<ChatRoomDto> GetChatRooms(Guid userId)
    {
        return dbContext.ChatRoomMembers
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Select(x => x.ChatRoom)
            .Select(c => new
            {
                ChatRoom = c,
                DirectOtherMember = c.ChatType == ChatType.Direct
                    ? c.Members
                        .Where(m => m.UserId != userId)
                        .Select(m => m.User.Name)
                        .FirstOrDefault()
                    : null
            })
            .OrderByDescending(x => x.ChatRoom.LastMessageAt)
            .Select(x => new ChatRoomDto
            {
                ChatRoomId = x.ChatRoom.ChatRoomId,
                ChatType = x.ChatRoom.ChatType.ToString(),
                GroupDescription = x.ChatRoom.GroupDescription,
                GroupProfilePicture = x.ChatRoom.GroupProfilePicture,
                ChatRoomName = x.ChatRoom.ChatType == ChatType.Direct
                    ? x.DirectOtherMember
                    : x.ChatRoom.ChatRoomName
            });
    }


    public async Task DeleteChatRoom(Guid chatRoomId, Guid userId)
    {
        var chatRoom = dbContext.ChatRooms
            .FirstOrDefault(x => x.ChatRoomId == chatRoomId);

        if (chatRoom == null)
        {
            throw new NotFoundException("Chat room not found");
        }
        
        var user = dbContext.ChatRoomMembers
            .FirstOrDefault(x => x.ChatRoomId == chatRoomId && x.UserId == userId);
        if ((chatRoom.ChatType == ChatType.Group && user is not { IsAdmin: true })
            || (chatRoom.ChatType == ChatType.Direct && user == null))
        {
            throw new ForbiddenException("You are not allowed to delete this chat");
        }
        
        dbContext.ChatRooms.Remove(chatRoom);
        await dbContext.SaveChangesAsync();
    }

    public async Task<ChatRoomDto> CreateDirectChatRoom(Guid senderId, Guid receiverId)
    {
        
        var isExists = dbContext.Users.Any(x => x.UserId == receiverId);
        if (!isExists)
        {
            throw new NotFoundException("User not found");
        }
        
        var chatRoomName = senderId.CompareTo(receiverId) < 0
            ? $"{senderId}-{receiverId}"
            : $"{receiverId}-{senderId}";
        isExists = dbContext.ChatRooms.Any(x => x.ChatType == ChatType.Direct && chatRoomName == x.ChatRoomName);
        if (isExists)
        {
            throw new DuplicateException("Chat room already exists");
        }

        await using var tx = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var chatRoom = new ChatRoom()
            {
                ChatRoomName = chatRoomName,
                ChatType = ChatType.Direct
            };
            await dbContext.ChatRooms.AddAsync(chatRoom);
            await dbContext.SaveChangesAsync();
            
            List<ChatRoomMember> members =
            [
                new() { ChatRoomId = chatRoom.ChatRoomId, UserId = senderId },
                new() { ChatRoomId = chatRoom.ChatRoomId, UserId = receiverId }
            ];
            await dbContext.ChatRoomMembers.AddRangeAsync(members);
            await dbContext.SaveChangesAsync();
            await tx.CommitAsync();
            
            return await dbContext.ChatRooms
                .Where(c => c.ChatRoomId == chatRoom.ChatRoomId)
                .Select(c => new ChatRoomDto
                {
                    ChatRoomName = c.ChatRoomName,
                    ChatType = c.ChatType.ToString(),
                    GroupDescription = c.GroupDescription,
                    GroupProfilePicture = c.GroupProfilePicture,
                    Members = c.Members
                        .Select(m => new ChatRoomMemberDto
                        {
                            UserId = m.UserId,
                            UserName = m.User != null ? m.User.Name : null,
                            IsAdmin = m.IsAdmin
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<ChatRoomDto> CreateGroupChatRoom(Guid userId, ChatRoomDto chatRoomDto)
    {
        if (chatRoomDto?.ChatRoomName is null)
        {
            throw new InvalidDataException("Please provide chatRoomName");
        }
        await using var tx = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var chatRoom = new ChatRoom()
            {
                ChatRoomName = chatRoomDto.ChatRoomName,
                ChatType = ChatType.Group,
                GroupDescription = chatRoomDto.GroupDescription
            };
            
            await dbContext.ChatRooms.AddAsync(chatRoom);
            await dbContext.SaveChangesAsync();
            foreach (var member in chatRoomDto.Members)
            {
                var memberChatRoom = new ChatRoomMember()
                {
                    ChatRoomId = chatRoom.ChatRoomId,
                    UserId = member.UserId,
                    IsAdmin = member.IsAdmin
                };
                await dbContext.ChatRoomMembers.AddAsync(memberChatRoom);
            }

            await dbContext.SaveChangesAsync();
            await tx.CommitAsync();
            return await dbContext.ChatRooms
                .Where(c => c.ChatRoomId == chatRoom.ChatRoomId)
                .Select(c => new ChatRoomDto
                {
                    ChatRoomName = c.ChatRoomName,
                    ChatType = c.ChatType.ToString(),
                    GroupDescription = c.GroupDescription,
                    GroupProfilePicture = c.GroupProfilePicture,
                    Members = c.Members
                        .Select(m => new ChatRoomMemberDto
                        {
                            UserId = m.UserId,
                            UserName = m.User != null ? m.User.Name : null,
                            IsAdmin = m.IsAdmin
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public ChatRoomDto? GetChatRoomById(Guid chatroomId)
    {
        return dbContext.ChatRooms
            .Where(c => c.ChatRoomId == chatroomId)
            .Select(c => new ChatRoomDto
            {
                ChatRoomName = c.ChatRoomName,
                ChatType = c.ChatType.ToString(),
                GroupDescription = c.GroupDescription,
                GroupProfilePicture = c.GroupProfilePicture,
                Members = c.Members
                    .Select(m => new ChatRoomMemberDto
                    {
                        UserId = m.UserId,
                        UserName = m.User != null ? m.User.Name : null,
                        IsAdmin = m.IsAdmin
                    })
                    .ToList()
            })
            .AsNoTracking().FirstOrDefault();
    }

    public async Task<ChatRoomDto> EditChatRoom(Guid chatId, ChatRoomDto chatRoomDto)
    {
        var chatRoom = dbContext.ChatRooms
            .FirstOrDefault(x => x.ChatRoomId == chatId);
        if (chatRoom == null)
        {
            throw new NotFoundException("Chat room not found");
        }

        chatRoom.ChatRoomName = chatRoomDto.ChatRoomName;
        chatRoom.GroupDescription = chatRoomDto.GroupDescription;
        chatRoom.GroupProfilePicture = chatRoomDto.GroupProfilePicture;

        dbContext.ChatRooms.Update(chatRoom);
        await dbContext.SaveChangesAsync();
        return await dbContext.ChatRooms
            .Where(c => c.ChatRoomId == chatId)
            .Select(c => new ChatRoomDto
            {
                ChatRoomName = c.ChatRoomName,
                ChatType = c.ChatType.ToString(),
                GroupDescription = c.GroupDescription,
                GroupProfilePicture = c.GroupProfilePicture,
                Members = c.Members
                    .Select(m => new ChatRoomMemberDto
                    {
                        UserId = m.UserId,
                        UserName = m.User != null ? m.User.Name : null,
                        IsAdmin = m.IsAdmin
                    })
                    .ToList()
            })
            .AsNoTracking().FirstOrDefaultAsync();;
    }
}