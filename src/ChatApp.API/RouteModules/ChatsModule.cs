using Carter;
using ChatApp.API.Authorization;
using ChatApp.Application.DTOs;
using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.API.RouteModules;

public class ChatsModule() : CarterModule("/chats")
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("", (IChatRoomService chatRoomService, IUserContext userContext) =>
        {
            try
            {
                var chats = chatRoomService.GetChatRooms(userContext.UserId!.Value);
                return Results.Ok(chats);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.StatusCode(500);
            }
        }).RequireAuthorization();
        
        app.MapDelete("/{chatroomId}", (Guid chatroomId, IChatRoomService chatRoomService, IUserContext userContext) =>
        {
            try
            {
                chatRoomService.DeleteChatRoom(chatroomId, userContext.UserId!.Value);
                return Results.NoContent();
            }
            catch (ForbiddenException ex)
            {
                Console.WriteLine(ex.Message);
                return Results.Unauthorized();
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                return Results.Problem("Chat room not found", statusCode: StatusCodes.Status404NotFound);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.StatusCode(500);
            }
        }).RequireAuthorization();
        
        app.MapGet("/{chatroomId}", (Guid chatroomId, IChatRoomService chatRoomService) =>
        {
            try
            {
                var chat = chatRoomService.GetChatRoomById(chatroomId);
                if (chat == null)
                {
                    return Results.Problem("Chat room not found", statusCode: StatusCodes.Status404NotFound);
                }
                
                return Results.Ok(chat);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.StatusCode(500);
            }
        }).RequireAuthorization();
        
        app.MapPut("/{chatroomId}", async (string chatroomId, [FromBody] ChatRoomDto chatRoom, IChatRoomService chatRoomService) =>
        {
            if (!Guid.TryParse(chatroomId, out var chatId))
            {
                return Results.BadRequest("Invalid chatroom Id");
            }

            try
            {
                var updatedChatRoom = await chatRoomService.EditChatRoom(chatId, chatRoom);
                return Results.Ok(updatedChatRoom);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                return Results.Problem(ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.StatusCode(500);
            }
        }).RequireAuthorization();
        
        app.MapPost("/direct", async (CreateDirectChatDto createDirectChatDto, IUserContext userContext, IChatRoomService chatRoomService) =>
        {
            
            if (!Guid.TryParse(createDirectChatDto.ReceiverUserId, out var receiverId))
            {
                return Results.BadRequest("Invalid Receiver Id");
            }

            try
            {
                var chatRoom = await chatRoomService.CreateDirectChatRoom(userContext.UserId!.Value, receiverId);
                return Results.Ok(chatRoom);
            }
            catch (DuplicateException ex)
            {
                Console.WriteLine(ex.Message);
                return Results.Problem(ex.Message, statusCode: StatusCodes.Status409Conflict);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
                return Results.Problem(ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return Results.StatusCode(500);
            }
        }).RequireAuthorization();
        
        app.MapPost("/group", async (ChatRoomDto chatroom, IChatRoomService chatRoomService, IUserContext userContext) =>
        {
            try
            {
                var chatRoom = await chatRoomService.CreateGroupChatRoom(userContext.UserId!.Value, chatroom);
                return Results.Ok(chatRoom);
            }
            catch (InvalidDataException ex)
            {
                Console.WriteLine(ex.Message);
                return Results.Problem(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.StatusCode(500);
            }
        }).RequireAuthorization();
    }
}