using Platform.Domain.Interfaces;

namespace Platform.Domain.Entities;

public class TicketContact : IOrgScoped
{
    public Guid TicketId { get; set; }
    public Guid ContactId { get; set; }
    public DateTime LinkedAt { get; set; }

    // Navigation properties
    public Ticket Ticket { get; set; } = null!;
    public Contact Contact { get; set; } = null!;

    // For IOrgScoped - derived from Ticket
    public Guid OrganisationId => Ticket?.OrganisationId ?? Guid.Empty;
}
