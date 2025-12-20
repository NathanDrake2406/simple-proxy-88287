using Platform.Domain.Enums;
using Platform.Domain.Interfaces;

namespace Platform.Domain.Entities;

public class Member : IOrgScoped
{
    public Guid Id { get; set; }
    public Guid OrganisationId { get; set; }
    public Guid UserId { get; set; }
    public MemberRole Role { get; set; }
    public DateTime InvitedAt { get; set; }
    public DateTime? JoinedAt { get; set; }

    // Navigation properties
    public Organisation Organisation { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();
    public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Invitation> SentInvitations { get; set; } = new List<Invitation>();
}
