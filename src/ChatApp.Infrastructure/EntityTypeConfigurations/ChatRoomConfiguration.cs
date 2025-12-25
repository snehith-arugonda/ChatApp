using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Infrastructure.EntityTypeConfigurations;

public class ChatRoomConfiguration : IEntityTypeConfiguration<ChatRoom>
{
    public void Configure(EntityTypeBuilder<ChatRoom> modelBuilder)
    {
        modelBuilder.HasKey(x => x.ChatRoomId);
        
        modelBuilder
            .Property(x => x.ChatRoomId)
            .HasDefaultValueSql("uuid_generate_v4()");

        modelBuilder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");

        modelBuilder
            .HasMany(x => x.Members)
            .WithOne(c => c.ChatRoom)
            .HasForeignKey(x => x.ChatRoomId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder
            .HasMany(x => x.Messages)
            .WithOne(c => c.ChatRoom)
            .HasForeignKey(x => x.ChatRoomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}