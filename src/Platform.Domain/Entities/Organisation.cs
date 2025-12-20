namespace Platform.Domain.Entities;

public class Organisation
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public ICollection<Member> Members { get; set; } = new List<Member>();
    public ICollection<Contact> Contacts { get; set; } = new List<Contact>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();
}
