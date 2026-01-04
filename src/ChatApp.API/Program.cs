using Carter;
using ChatApp.API.Authorization;
using ChatApp.API.DI;
using ChatApp.API.Hubs;
using ChatApp.API.Middlewares;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Postgres");
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddDbContext<ChatAppDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddBlobStorage();
builder.Services.AddRedisCache(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddKeyCloakAuthentication();
builder.Services.AddCarter();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSwaggerGen();
builder.Services.AddDomainServices();
// builder.Services.AddScoped<IUserIdProvider, EmailUserIdProvider>();
builder.Services.AddScoped<IUserContext, UserContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.UseMiddleware<UserProvisioningMiddleware>();
app.MapCarter();
app.MapControllers();
app.MapHub<ChatHub>("/chatHub").RequireAuthorization();
app.Run();
