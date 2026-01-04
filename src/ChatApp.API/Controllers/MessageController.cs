using System.Text.Json;
using ChatApp.API.Authorization;
using ChatApp.API.Hubs;
using ChatApp.Application.Common;
using ChatApp.Application.DTOs;
using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Distributed;

namespace ChatApp.API.Controllers;

[ApiController]
[Route("chats/{chatRoomId}/messages")]
[Authorize]
public class MessageController(IDistributedCache distributedCache, IMessageService messageService)
    : ControllerBase
{
    [HttpGet]
    public IActionResult GetMessages([FromRoute] Guid chatRoomId, [FromQuery] DateTime? cursor, [FromQuery] Guid? messageId,  [FromQuery] PaginationDirection direction = PaginationDirection.Older)
    {
        try
        {
            var query = new PaginationQuery(cursor, messageId, direction);
            var cacheKey = cursor == null
                ? $"chatroom:{chatRoomId}:latest"
                : $"chatroom:{chatRoomId}:{direction}:{cursor:o}:{messageId}";
                
            var cachedMessage = distributedCache.GetString(cacheKey);
            if (cachedMessage != null)
            {
                return Ok(JsonSerializer.Deserialize<List<ResponseMessageDto>>(cachedMessage));
            }
                
            var messages = messageService.GetMessagesByChatRoom(chatRoomId, query);
            distributedCache.SetString(cacheKey, JsonSerializer.Serialize(messages), new DistributedCacheEntryOptions()
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2),
            });
                
            return Ok(messages);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return StatusCode(500);
        }
    }

    [HttpPost]
    public async Task<IActionResult> PostMessage([FromRoute] Guid chatRoomId, [FromForm] PostMessageDto postMessage, IUserContext userContext, IHubContext<ChatHub> hub)
    {
        try
        {
            var message = await messageService.AddMessageAsync(chatRoomId, userContext.UserId!.Value, postMessage);
            await distributedCache.RemoveAsync($"chatroom:{chatRoomId}:latest");
            // send message in chat
            await hub.Clients.Group($"chat-{chatRoomId}").SendAsync("ReceiveMessage", chatRoomId, userContext.UserName, message.MessageContent, message.MessageDate, message.Attachments);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            await hub.Clients.User(userContext.UserId.ToString()!).SendAsync("Error", ex.Message);
            return StatusCode(400);
        }
        catch (NotFoundException ex)
        {
            Console.WriteLine(ex.Message);
            await hub.Clients.User(userContext.UserId.ToString()!).SendAsync("Error", ex.Message);
            return StatusCode(400);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            await hub.Clients.User(userContext.UserId.ToString()!).SendAsync("Error", "An unknow error occured");
            return StatusCode(400);
        }
    }

    [HttpDelete]
    [Route("{messageId}")]
    public IActionResult DeleteMessage(Guid chatRoomId, Guid messageId)
    {
        try
        {
            messageService.DeleteMessage(chatRoomId, messageId);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            Console.WriteLine(ex.Message);
            return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return StatusCode(500);
        }
    }
}