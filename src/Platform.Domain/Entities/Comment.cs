using Platform.Domain.Enums;
using Platform.Domain.Interfaces;

namespace Platform.Domain.Entities;

public class Comment : IOrgScoped
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Guid AuthorId { get; set; }
    public CommentAuthorType AuthorType { get; set; }
    public required string Body { get; set; }
    public bool IsInternal { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Ticket Ticket { get; set; } = null!;

    // For IOrgScoped - derived from Ticket
    public Guid OrganisationId => Ticket?.OrganisationId ?? Guid.Empty;
}
