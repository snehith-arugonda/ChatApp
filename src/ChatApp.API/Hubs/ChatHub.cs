using ChatApp.API.Authorization;
using ChatApp.Application.DTOs;
using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.API.Hubs;

[Authorize]
public class ChatHub(IChatRoomService chatRoomService
    , IUserContext userContext
    , IMessageService messageService) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var authorizedUserId = userContext.UserId;
        if (authorizedUserId != null)
        {
            var chats = chatRoomService.GetChatRooms(authorizedUserId!.Value);
            foreach (var chat in chats)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"chat-{chat.ChatRoomId}");
            }
        }

        await base.OnConnectedAsync();
    }

    public async Task SendMessage(Guid chatRoomId, Guid userId, PostMessageDto postMessage)
    {
        try
        {
            await messageService.AddMessageAsync(chatRoomId, userId, postMessage);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
        catch (NotFoundException ex)
        {
            Console.WriteLine(ex.Message);
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            await Clients.Caller.SendAsync("Error", "An unknow error occured");
        }
        
        // send message in chat
        await Clients.Group($"chat-{chatRoomId}").SendAsync("ReceiveMessage", chatRoomId, postMessage);
        Console.WriteLine($"{chatRoomId} send message to {Context.ConnectionId}");
    }

    public async Task SendDirectMessage(Guid senderId, Guid receiverId, string message)
    {
        try
        {
            var chatRoomId = messageService.SaveDirectMessage(senderId, receiverId, message);
            // send message in chat
            await Clients.Group($"chat-{chatRoomId}").SendAsync("ReceiveMessage", chatRoomId, message);
            Console.WriteLine($"{chatRoomId} send message to {Context.ConnectionId}");
        }
        catch (ArgumentException ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", "Something went wrong. Please try again.");
            Console.WriteLine(ex);
        }
    }
}