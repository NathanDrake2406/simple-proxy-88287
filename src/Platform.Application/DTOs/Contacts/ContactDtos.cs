namespace Platform.Application.DTOs.Contacts;

public record CreateContactDto
{
    public required string Name { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Company { get; init; }
    public string? Notes { get; init; }
}

public record ContactDto
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Company { get; init; }
    public string? Notes { get; init; }
    public required DateTime CreatedAt { get; init; }
}

public record UpdateContactDto
{
    public string? Name { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Company { get; init; }
    public string? Notes { get; init; }
}
