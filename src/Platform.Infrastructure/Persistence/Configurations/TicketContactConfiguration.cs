using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Entities;

namespace Platform.Infrastructure.Persistence.Configurations;

public class TicketContactConfiguration : IEntityTypeConfiguration<TicketContact>
{
    public void Configure(EntityTypeBuilder<TicketContact> builder)
    {
        builder.ToTable("ticket_contacts");

        builder.HasKey(tc => new { tc.TicketId, tc.ContactId });

        builder.Property(tc => tc.TicketId)
            .HasColumnName("ticket_id")
            .IsRequired();

        builder.Property(tc => tc.ContactId)
            .HasColumnName("contact_id")
            .IsRequired();

        builder.Property(tc => tc.LinkedAt)
            .HasColumnName("linked_at")
            .IsRequired();

        builder.HasOne(tc => tc.Ticket)
            .WithMany(t => t.TicketContacts)
            .HasForeignKey(tc => tc.TicketId);

        builder.HasOne(tc => tc.Contact)
            .WithMany(c => c.TicketContacts)
            .HasForeignKey(tc => tc.ContactId);

        // Ignore OrganisationId as it's computed
        builder.Ignore(tc => tc.OrganisationId);
    }
}
