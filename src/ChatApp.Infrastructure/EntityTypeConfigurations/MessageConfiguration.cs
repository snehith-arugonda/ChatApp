using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Infrastructure.EntityTypeConfigurations;

public class MessageConfiguration :  IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> modelBuilder)
    {
        modelBuilder.HasKey(x => x.MessageId);
        
        modelBuilder
            .Property(x => x.MessageId)
            .HasDefaultValueSql("uuid_generate_v4()");
        
        modelBuilder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("NOW()");

        modelBuilder.HasIndex(x => new { x.ChatRoomId, x.CreatedAt, x.MessageId });
        
        modelBuilder
            .HasMany(x => x.MessageReadReceipts)
            .WithOne(x => x.Message)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder
            .HasMany(x => x.MessageAttachments)
            .WithOne(x => x.Message)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}