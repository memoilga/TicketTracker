using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Infrastructure.Persistence.EntityConfigurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id");
        builder.Property(u => u.Email).HasColumnName("email").IsRequired();
        builder.Property(u => u.EmailNormalized).HasColumnName("email_normalized").IsRequired();
        builder.Property(u => u.PasswordHash).HasColumnName("password_hash").IsRequired();
        builder.Property(u => u.IsEmailVerified).HasColumnName("is_email_verified").IsRequired().HasDefaultValue(false);
        builder.Property(u => u.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(u => u.ModifiedAtUtc).HasColumnName("modified_at_utc").IsRequired();
        builder.HasIndex(u => u.EmailNormalized).IsUnique().HasDatabaseName("uq_users_email_normalized");
    }
}
