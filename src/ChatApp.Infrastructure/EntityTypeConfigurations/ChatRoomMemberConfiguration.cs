using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Infrastructure.EntityTypeConfigurations;

public class ChatRoomMemberConfiguration : IEntityTypeConfiguration<ChatRoomMember>
{
    public void Configure(EntityTypeBuilder<ChatRoomMember> modelBuilder)
    {
        modelBuilder.HasKey(x => new { x.ChatRoomId, x.UserId });
        modelBuilder.Property(x => x.JoinedAt).HasDefaultValueSql("NOW()");
    }
}