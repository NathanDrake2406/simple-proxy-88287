using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Domain.Entities;

namespace Platform.Infrastructure.Persistence.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("members");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");

        builder.Property(m => m.OrganisationId)
            .HasColumnName("organisation_id")
            .IsRequired();

        builder.Property(m => m.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(m => m.Role)
            .HasColumnName("role")
            .IsRequired();

        builder.Property(m => m.InvitedAt)
            .HasColumnName("invited_at")
            .IsRequired();

        builder.Property(m => m.JoinedAt)
            .HasColumnName("joined_at");

        builder.HasIndex(m => m.OrganisationId);
        builder.HasIndex(m => new { m.OrganisationId, m.UserId }).IsUnique();

        builder.HasOne(m => m.Organisation)
            .WithMany(o => o.Members)
            .HasForeignKey(m => m.OrganisationId);

        builder.HasOne(m => m.User)
            .WithMany(u => u.Memberships)
            .HasForeignKey(m => m.UserId);
    }
}
