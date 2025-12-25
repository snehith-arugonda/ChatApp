using ChatApp.API.Authorization;
using ChatApp.Application.Interfaces;
using ChatApp.Infrastructure.BlobStorage;
using ChatApp.Infrastructure.Data;
using ChatApp.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.API.DI;

public static class ConfigureServices
{
    public static void AddKeyCloakAuthentication(this IServiceCollection services)
    {
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.Authority = "http://localhost:8080/realms/master";
                options.Audience = "chat-app"; // backend client-id from Keycloak
                options.RequireHttpsMetadata = false;

                // 👇 Important for SignalR WebSockets
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // SignalR sends token via query string: ?access_token=JWT
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) &&
                            path.StartsWithSegments("/chatHub"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });
        
        services.AddAuthorization();
    }

    public static void AddBlobStorage(this IServiceCollection services )
    {
        services.AddSingleton<BlobStorageClientFactory>();
        services.AddScoped<IBlobService, BlobService>();
    }

    public static void AddRedisCache(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis");
            options.InstanceName = "ChatApp";
        });
    }

    public static void AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<IChatRoomService, ChatRoomService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IChatMemberService, ChatMemberService>();
        services.AddScoped<IProfileService, ProfileService>();
    }
}