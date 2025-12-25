using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Infrastructure.EntityTypeConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> modelBuilder)
    {
        modelBuilder.HasKey(x => x.UserId);
        
        modelBuilder
            .Property(x => x.UserId)
            .HasDefaultValueSql("uuid_generate_v4()");

        modelBuilder .HasIndex(x => x.Name).IsUnique();
        modelBuilder .HasIndex(x => x.Email).IsUnique();

        modelBuilder.Property(x => x.Email).IsRequired();
        modelBuilder.Property(x => x.Name).IsRequired();

        modelBuilder
            .HasMany(x => x.ChatRoomMembers)
            .WithOne(c => c.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder
            .HasMany(x => x.Messages)
            .WithOne(x => x.Sender)
            .HasForeignKey(x => x.SenderId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasPrincipalKey(x => x.UserId);
    }
}