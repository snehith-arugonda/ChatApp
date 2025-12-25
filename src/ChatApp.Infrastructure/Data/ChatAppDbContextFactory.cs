using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ChatApp.Infrastructure.Data;

public class ChatAppDbContextFactory : IDesignTimeDbContextFactory<ChatAppDbContext>
{
    public ChatAppDbContext CreateDbContext(string[] args)
    {
        // Look for appsettings.json inside the API project
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "ChatApp.API");

        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.development.json", optional: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<ChatAppDbContext>();
        optionsBuilder.UseNpgsql(config.GetConnectionString("Postgres"));

        return new ChatAppDbContext(optionsBuilder.Options);
    }
}