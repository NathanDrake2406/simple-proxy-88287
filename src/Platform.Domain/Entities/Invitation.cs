using Platform.Domain.Enums;
using Platform.Domain.Interfaces;

namespace Platform.Domain.Entities;

public class Invitation : IOrgScoped
{
    public Guid Id { get; set; }
    public Guid OrganisationId { get; set; }
    public required string Email { get; set; }
    public MemberRole Role { get; set; }
    public required string Token { get; set; }
    public Guid InvitedById { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? AcceptedAt { get; set; }

    // Navigation properties
    public Organisation Organisation { get; set; } = null!;
    public Member InvitedBy { get; set; } = null!;

    public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    public bool IsAccepted => AcceptedAt.HasValue;
}
