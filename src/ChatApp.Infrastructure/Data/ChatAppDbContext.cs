using ChatApp.Domain;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.EntityTypeConfigurations;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Data;
public class ChatAppDbContext(DbContextOptions<ChatAppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<ChatRoom> ChatRooms { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<ChatRoomMember> ChatRoomMembers { get; set; }
    public DbSet<MessageReadReceipt> MessageReadReceipts { get; set; }
    public DbSet<MessageAttachment>  MessageAttachments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasPostgresExtension("uuid-ossp");

        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new ChatRoomConfiguration());
        modelBuilder.ApplyConfiguration(new MessageConfiguration());
        modelBuilder.ApplyConfiguration(new ChatRoomMemberConfiguration());
        modelBuilder.ApplyConfiguration(new MessageReadReceiptConfiguration());
        modelBuilder.ApplyConfiguration(new MessageAttachmentConfiguration());
    }
}