using Carter;
using ChatApp.API.Authorization;
using ChatApp.Application.Exceptions;
using ChatApp.Application.Interfaces;
using ChatApp.Domain.Entities;

namespace ChatApp.API.RouteModules;

public class ProfileModule() : CarterModule("/api")
{
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/me", (IProfileService profileService, IUserContext userContext) =>
        {
            try
            {
                var user = profileService.GetProfile(userContext.UserId!.Value);
                return Results.Ok(user);
            }
            catch (NotFoundException ex)
            {
                return Results.NotFound(ex.Message);
            }
        });
        
        app.MapPut("/me", (User? user, IProfileService profileService) =>
        {
            if (user == null)
            {
                return Results.BadRequest();
            }
            
            profileService.EditProfile(user);
            return null;
        });
        
        app.MapPut("/status", (short status, IProfileService profileService) =>
        {
            if (status == 0)
            {
                return Results.BadRequest();
            }
            
            profileService.ChangeStatus(status);
            return null;
        });
    }
}