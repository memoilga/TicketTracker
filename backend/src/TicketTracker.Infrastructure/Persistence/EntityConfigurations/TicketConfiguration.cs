using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketTracker.Domain.Entities;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Infrastructure.Persistence.EntityConfigurations;

public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("tickets", table =>
        {
            table.HasCheckConstraint("ck_tickets_type", "type IN ('bug', 'feature', 'fix')");
            table.HasCheckConstraint("ck_tickets_state", "state IN ('new', 'ready_for_implementation', 'in_progress', 'ready_for_acceptance', 'done')");
        });
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.TeamId).HasColumnName("team_id").IsRequired();
        builder.Property(t => t.EpicId).HasColumnName("epic_id");
        builder.Property(t => t.Type)
            .HasColumnName("type")
            .HasConversion(value => TicketTypes.ToCanonicalString(value), value => ParseType(value))
            .IsRequired();
        builder.Property(t => t.State)
            .HasColumnName("state")
            .HasConversion(value => TicketStates.ToCanonicalString(value), value => ParseState(value))
            .IsRequired();
        builder.Property(t => t.Title).HasColumnName("title").IsRequired();
        builder.Property(t => t.Body).HasColumnName("body").IsRequired();
        builder.Property(t => t.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(t => t.ModifiedAtUtc).HasColumnName("modified_at_utc").IsRequired();
        builder.Property(t => t.CreatedByUserId).HasColumnName("created_by_user_id").IsRequired();
        builder.HasIndex(t => new { t.TeamId, t.State }).HasDatabaseName("ix_tickets_team_id_state");
        builder.HasIndex(t => t.EpicId).HasDatabaseName("ix_tickets_epic_id");
        builder.HasOne<Team>().WithMany().HasForeignKey(t => t.TeamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Epic>().WithMany().HasForeignKey(t => t.EpicId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(t => t.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }

    private static TicketType ParseType(string value)
    {
        if (TicketTypes.TryParse(value, out TicketType type))
        {
            return type;
        }

        throw new InvalidOperationException($"Unknown ticket type value: {value}");
    }

    private static TicketState ParseState(string value)
    {
        if (TicketStates.TryParse(value, out TicketState state))
        {
            return state;
        }

        throw new InvalidOperationException($"Unknown ticket state value: {value}");
    }
}
