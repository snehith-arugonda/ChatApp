using ChatApp.Application.Common;
using ChatApp.Application.DTOs;
using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.BlobStorage;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Services;

public class MessageService(ChatAppDbContext dbContext, IBlobService blobService) : IMessageService
{
    public IEnumerable<ResponseMessageDto> GetMessagesByChatRoom(Guid chatroomId, PaginationQuery query)
    {
        var queryable = dbContext.Messages.AsNoTracking()
            .Where(m => m.ChatRoomId == chatroomId);
        if (query is { Cursor: not null, MessageId: not null })
        {
            queryable = queryable.Where(x => x.CreatedAt < query.Cursor 
                                             || (x.CreatedAt == query.Cursor &&
                                             x.MessageId.CompareTo(query.MessageId) < 0));
        }
        
        return queryable.OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(x => x.MessageId)
            .Take(query.Limit)
            .Include(x => x.Sender)
            .Include(x => x.MessageAttachments)
            .Select(x => new ResponseMessageDto() 
                {
                    MessageId = x.MessageId,
                    Sender = x.Sender.Name, 
                    MessageContent = x.MessageContent,
                    MessageDate = x.CreatedAt,
                    Attachments = x.MessageAttachments.Select(y => y.FileName).ToList()
                }).OrderBy(x => x.MessageDate).ThenBy(x => x.MessageId).ToList();
    }

    public async Task<Guid> SaveDirectMessage(Guid senderId, Guid receiverId, string message)
    {
        if (message == null)
        {
            throw new ArgumentException(null, nameof(message));
        }
        
        var doesReceiverExists = dbContext.Users.Any(x => x.UserId == receiverId);
        if (!doesReceiverExists)
        {
            throw new InvalidOperationException("Cannot send message to given Receiver as receiver doesn't exist");    
        }
        
        await using var tx = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var chatRoom = new ChatRoom
            {
                ChatRoomName = senderId.CompareTo(receiverId) < 0
                    ? $"{senderId}-{receiverId}"
                    : $"{receiverId}-{senderId}",
                ChatType = ChatType.Direct
            };
            await dbContext.ChatRooms.AddAsync(chatRoom);
            
            var members = new List<ChatRoomMember>
            {
                new() { ChatRoomId = chatRoom.ChatRoomId, UserId = senderId },
                new() { ChatRoomId = chatRoom.ChatRoomId, UserId = receiverId }
            };
            
            await dbContext.ChatRoomMembers.AddRangeAsync(members);

            //save message to database
            await dbContext.Messages.AddAsync(new Message
            {
                ChatRoomId = chatRoom.ChatRoomId,
                MessageContent = message,
            });

            chatRoom.LastMessageAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();
            await tx.CommitAsync();
            return chatRoom.ChatRoomId;
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<ResponseMessageDto> AddMessageAsync(Guid chatRoomId, Guid senderId, PostMessageDto postMessageDto)
    {
        if (string.IsNullOrWhiteSpace(postMessageDto.MessageContent) && (postMessageDto.Attachments is null || postMessageDto.Attachments.Count == 0))
        {
            throw new ArgumentException("Both Message and Attachments cannot be empty.");
        }
        
        var chatRoom = dbContext.ChatRooms.FirstOrDefault(x => x.ChatRoomId == chatRoomId);
        if (chatRoom == null)
        {
            throw new NotFoundException("Chat room not found");
        }

        await using var tx = await dbContext.Database.BeginTransactionAsync();
        try
        {
            var message = new Message
            {
                ChatRoomId = chatRoomId,
                MessageContent = postMessageDto.MessageContent ?? string.Empty,
                SenderId = senderId,
                MessageAttachments = new List<MessageAttachment>()
            };
            //save message to database
            await dbContext.Messages.AddAsync(message);
            await dbContext.SaveChangesAsync();

            if (postMessageDto.Attachments is not null)
                foreach (var attachment in postMessageDto.Attachments)
                {
                    var blobName = $"{message.MessageId}/{Guid.NewGuid()}_{attachment.FileName}";
                    var fileUrl = blobService.UploadAsync(attachment.OpenReadStream(), blobName, attachment.ContentType);
                    var att = new MessageAttachment()
                    {
                        MessageId = message.MessageId,
                        FileName = attachment.FileName,
                        ContentType = attachment.ContentType,
                        UploadedAt = DateTime.UtcNow,
                        FileUrl = fileUrl, //need to update this with the blob or any storage URL where file is uploaded
                        FileSize = attachment.Length
                    };
                    
                    dbContext.MessageAttachments.Add(att);
                    await dbContext.SaveChangesAsync();
                }

            chatRoom.LastMessageAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();
            await tx.CommitAsync();
            return new ResponseMessageDto()
            {
                MessageId = message.MessageId,
                MessageContent = message.MessageContent,
                MessageDate = message.CreatedAt,
                Attachments = message.MessageAttachments.Select(x => x.FileName).ToList()
            };
        }
        catch (Exception)
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public Message EditMessage(Guid messageId, PostMessageDto postMessageDto)
    {
        var message = dbContext.Messages.FirstOrDefault(x => x.MessageId == messageId);
        if (message == null)
        {
            throw new NotFoundException("Message not found");
        }
         
        message.MessageContent = postMessageDto.MessageContent;
        dbContext.SaveChanges();
        return message;
    }

    public void DeleteMessage(Guid chatroomId, Guid messageId)
    {
        var message = dbContext.Messages.FirstOrDefault(x => x.ChatRoomId == chatroomId && x.MessageId == messageId);
        if (message == null)
        {
            throw new NotFoundException("Message not found");
        }
        
        dbContext.Messages.Remove(message);
        dbContext.SaveChanges();
    }
    
}