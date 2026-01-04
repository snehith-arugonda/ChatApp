// using System.Text.Json;
// using Carter;
// using ChatApp.API.Authorization;
// using ChatApp.API.Hubs;
// using ChatApp.Application.Common;
// using ChatApp.Application.DTOs;
// using ChatApp.Application.Exceptions;
// using ChatApp.Application.Interfaces;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.SignalR;
// using Microsoft.Extensions.Caching.Distributed;
//
// namespace ChatApp.API.RouteModules;
//
// public class MessagesModule(): CarterModule("/chats")
// {
//     public override void AddRoutes(IEndpointRouteBuilder app)
//     {
//         app.MapGet("/{ChatRoomId}/messages/", (Guid chatroomId, [FromQuery] DateTime? cursor, [FromQuery] Guid? messageId, IDistributedCache distributedCache, IMessageService messageService, [FromQuery] PaginationDirection direction = PaginationDirection.Older) =>
//         {
//             try
//             {
//                 var query = new PaginationQuery(cursor, messageId, direction);
//                 var cacheKey = cursor == null
//                     ? $"chatroom:{chatroomId}:latest"
//                     : $"chatroom:{chatroomId}:{direction}:{cursor:o}:{messageId}";
//                 
//                 var cachedMessage = distributedCache.GetString(cacheKey);
//                 if (cachedMessage != null)
//                 {
//                     return Results.Ok(JsonSerializer.Deserialize<List<ResponseMessageDto>>(cachedMessage));
//                 }
//                 
//                 var messages = messageService.GetMessagesByChatRoom(chatroomId, query);
//                 distributedCache.SetString(cacheKey, JsonSerializer.Serialize(messages), new DistributedCacheEntryOptions()
//                 {
//                     AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2),
//                 });
//                 
//                 return Results.Ok(messages);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine(ex.Message);
//                 return Results.StatusCode(500);
//             }
//         }).RequireAuthorization();
//         
//         app.MapPost("/{chatRoomId}/messages",  async (Guid chatRoomId, [FromForm] PostMessageDto postMessage, IUserContext userContext, IHubContext<ChatHub> hub, IMessageService messageService, IDistributedCache cache) =>
//         {
//             try
//             {
//                 var message = await messageService.AddMessageAsync(chatRoomId, userContext.UserId!.Value, postMessage);
//                 await cache.RemoveAsync($"chatroom:{chatRoomId}:latest");
//                 // send message in chat
//                 await hub.Clients.Group($"chat-{chatRoomId}").SendAsync("ReceiveMessage", chatRoomId, userContext.UserName, message.MessageContent, message.MessageDate, message.Attachments);
//                 return Results.Ok();
//             }
//             catch (ArgumentException ex)
//             {
//                 Console.WriteLine(ex.Message);
//                 await hub.Clients.User(userContext.UserId.ToString()!).SendAsync("Error", ex.Message);
//                 return Results.StatusCode(400);
//             }
//             catch (NotFoundException ex)
//             {
//                 Console.WriteLine(ex.Message);
//                 await hub.Clients.User(userContext.UserId.ToString()!).SendAsync("Error", ex.Message);
//                 return Results.StatusCode(400);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine(ex.Message);
//                 await hub.Clients.User(userContext.UserId.ToString()!).SendAsync("Error", "An unknow error occured");
//                 return Results.StatusCode(400);
//             }
//         }).Accepts<PostMessageDto>("multipart/form-data").RequireAuthorization().DisableAntiforgery();
//         
//         app.MapDelete("/{chatRoomId}/messages{messageId}", (Guid chatroomId, Guid messageId, IMessageService messageService) =>
//         {
//             try
//             {
//                 messageService.DeleteMessage(chatroomId, messageId);
//                 return Results.NoContent();
//             }
//             catch (NotFoundException ex)
//             {
//                 Console.WriteLine(ex.Message);
//                 return Results.Problem(ex.Message, statusCode: StatusCodes.Status404NotFound);
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine(ex.Message);
//                 return Results.StatusCode(500);
//             }
//         }).RequireAuthorization();
//     }
// }