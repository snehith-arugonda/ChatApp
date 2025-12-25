using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Infrastructure.EntityTypeConfigurations;

public class MessageReadReceiptConfiguration :  IEntityTypeConfiguration<MessageReadReceipt>
{
    public void Configure(EntityTypeBuilder<MessageReadReceipt> modelBuilder)
    {
        modelBuilder.HasKey(x => new { x.MessageId, x.UserId });

        modelBuilder.Property(x => x.ReadTime)
            .HasDefaultValueSql("NOW()");
        
        modelBuilder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}