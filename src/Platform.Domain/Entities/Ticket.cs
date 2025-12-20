using Platform.Domain.Enums;
using Platform.Domain.Interfaces;

namespace Platform.Domain.Entities;

public class Ticket : IOrgScoped
{
    public Guid Id { get; set; }
    public Guid OrganisationId { get; set; }
    public int TicketNumber { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public Guid CreatedById { get; set; }
    public Guid? AssigneeId { get; set; }
    public DateTime? DueAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    // Navigation properties
    public Organisation Organisation { get; set; } = null!;
    public Member CreatedBy { get; set; } = null!;
    public Member? Assignee { get; set; }
    public ICollection<TicketContact> TicketContacts { get; set; } = new List<TicketContact>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    // State machine methods
    public void Transition(TicketStatus newStatus)
    {
        ValidateTransition(newStatus);
        
        var oldStatus = Status;
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        // Track timestamps for specific transitions
        if (newStatus == TicketStatus.Resolved && oldStatus != TicketStatus.Resolved)
        {
            ResolvedAt = DateTime.UtcNow;
        }
        else if (newStatus == TicketStatus.Closed && oldStatus != TicketStatus.Closed)
        {
            ClosedAt = DateTime.UtcNow;
        }
        // Clear resolved timestamp if moving back from resolved
        else if (oldStatus == TicketStatus.Resolved && newStatus != TicketStatus.Resolved && newStatus != TicketStatus.Closed)
        {
            ResolvedAt = null;
        }
    }

    public void Assign(Guid? memberId)
    {
        AssigneeId = memberId;
        UpdatedAt = DateTime.UtcNow;
    }

    private void ValidateTransition(TicketStatus newStatus)
    {
        // Can't close before resolving
        if (newStatus == TicketStatus.Closed && Status != TicketStatus.Resolved)
        {
            throw new InvalidOperationException("Ticket must be resolved before it can be closed");
        }

        // Can't reopen a closed ticket
        if (Status == TicketStatus.Closed && newStatus != TicketStatus.Closed)
        {
            throw new InvalidOperationException("Cannot reopen a closed ticket");
        }
    }
}
