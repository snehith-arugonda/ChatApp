using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Infrastructure.EntityTypeConfigurations;

public class MessageAttachmentConfiguration : IEntityTypeConfiguration<MessageAttachment>
{
    public void Configure(EntityTypeBuilder<MessageAttachment> modelBuilder)
    {
        modelBuilder.HasKey(x => x.AttachmentId);
        
        modelBuilder
            .Property(x => x.AttachmentId)
            .HasDefaultValueSql("uuid_generate_v4()");
        
        modelBuilder.Property(x => x.UploadedAt)
            .HasDefaultValueSql("NOW()");
    }
}