using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Entities;

namespace Platform.Infrastructure.Persistence.Configurations;

public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
{
    public void Configure(EntityTypeBuilder<Invitation> builder)
    {
        builder.ToTable("invitations");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id");

        builder.Property(i => i.OrganisationId)
            .HasColumnName("organisation_id")
            .IsRequired();

        builder.Property(i => i.Email)
            .HasColumnName("email")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(i => i.Role)
            .HasColumnName("role")
            .IsRequired();

        builder.Property(i => i.Token)
            .HasColumnName("token")
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(i => i.Token).IsUnique();

        builder.Property(i => i.InvitedById)
            .HasColumnName("invited_by_id")
            .IsRequired();

        builder.Property(i => i.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(i => i.ExpiresAt)
            .HasColumnName("expires_at")
            .IsRequired();

        builder.Property(i => i.AcceptedAt)
            .HasColumnName("accepted_at");

        builder.HasIndex(i => i.Token)
            .HasFilter("accepted_at IS NULL");

        builder.HasOne(i => i.Organisation)
            .WithMany(o => o.Invitations)
            .HasForeignKey(i => i.OrganisationId);

        builder.HasOne(i => i.InvitedBy)
            .WithMany(m => m.SentInvitations)
            .HasForeignKey(i => i.InvitedById);

        // Ignore computed properties
        builder.Ignore(i => i.IsExpired);
        builder.Ignore(i => i.IsAccepted);
    }
}
