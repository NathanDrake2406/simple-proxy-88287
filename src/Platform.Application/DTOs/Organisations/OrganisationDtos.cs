namespace Platform.Application.DTOs.Organisations;

public record CreateOrganisationDto
{
    public required string Name { get; init; }
    public required string Slug { get; init; }
}

public record OrganisationDto
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public required DateTime CreatedAt { get; init; }
}

public record UpdateOrganisationDto
{
    public string? Name { get; init; }
}
