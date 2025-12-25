using Carter;
using ChatApp.Application.DTOs;
using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;

namespace ChatApp.API.RouteModules;

public class ChatMembersModule() : CarterModule("/chats")
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/{chatroomId}/members", (Guid chatroomId, IChatMemberService chatMemberService) =>
        {
            try
            {
                var chatMembers = chatMemberService.GetChatMembers(chatroomId);
                return Results.Ok(chatMembers);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.StatusCode(500);
            }
        }).RequireAuthorization();
        
        app.MapPost("/{chatroomId}/members", (Guid chatRoomId, ChatRoomMemberDto chatRoomMember, IChatMemberService chatMemberService) =>
        {
            try
            {
                var chatMember = chatMemberService.AddChatMember(chatRoomId, chatRoomMember);
                return Results.Ok(chatMember);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.StatusCode(500);
            }
        }).RequireAuthorization();
        
        app.MapDelete("/{chatroomId}/members/{userId}", (Guid chatroomId, Guid userId, IChatMemberService chatMemberService) =>
        {
            try
            {
                chatMemberService.RemoveChatMember(chatroomId, userId);
            }
            catch (NotFoundException ex)
            {
                return Results.Problem(ex.Message, statusCode: StatusCodes.Status404NotFound);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.StatusCode(500);
            }

            return Results.NoContent();
        }).RequireAuthorization();
    }
}