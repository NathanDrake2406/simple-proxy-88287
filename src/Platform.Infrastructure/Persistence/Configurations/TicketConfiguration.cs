using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Entities;

namespace Platform.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("tickets");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");

        builder.Property(t => t.OrganisationId)
            .HasColumnName("organisation_id")
            .IsRequired();

        builder.Property(t => t.TicketNumber)
            .HasColumnName("ticket_number")
            .IsRequired();

        builder.Property(t => t.Title)
            .HasColumnName("title")
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasColumnName("description")
            .IsRequired();

        builder.Property(t => t.Status)
            .HasColumnName("status")
            .IsRequired();

        builder.Property(t => t.Priority)
            .HasColumnName("priority")
            .IsRequired();

        builder.Property(t => t.CreatedById)
            .HasColumnName("created_by_id")
            .IsRequired();

        builder.Property(t => t.AssigneeId)
            .HasColumnName("assignee_id");

        builder.Property(t => t.DueAt)
            .HasColumnName("due_at");

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(t => t.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        builder.Property(t => t.ResolvedAt)
            .HasColumnName("resolved_at");

        builder.Property(t => t.ClosedAt)
            .HasColumnName("closed_at");

        builder.HasIndex(t => new { t.OrganisationId, t.TicketNumber }).IsUnique();
        builder.HasIndex(t => new { t.OrganisationId, t.Status });
        builder.HasIndex(t => new { t.OrganisationId, t.AssigneeId });
        builder.HasIndex(t => new { t.OrganisationId, t.CreatedAt });

        builder.HasOne(t => t.Organisation)
            .WithMany(o => o.Tickets)
            .HasForeignKey(t => t.OrganisationId);

        builder.HasOne(t => t.CreatedBy)
            .WithMany(m => m.CreatedTickets)
            .HasForeignKey(t => t.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Assignee)
            .WithMany(m => m.AssignedTickets)
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
