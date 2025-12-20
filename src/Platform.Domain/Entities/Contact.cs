using Platform.Domain.Interfaces;

namespace Platform.Domain.Entities;

public class Contact : IOrgScoped
{
    public Guid Id { get; set; }
    public Guid OrganisationId { get; set; }
    public required string Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Organisation Organisation { get; set; } = null!;
    public ICollection<TicketContact> TicketContacts { get; set; } = new List<TicketContact>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
