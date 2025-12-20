using Platform.Domain.Enums;

namespace Platform.Application.DTOs.Tickets;

public record CreateTicketDto
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public TicketPriority Priority { get; init; } = TicketPriority.Medium;
    public Guid? AssigneeId { get; init; }
    public DateTime? DueAt { get; init; }
}

public record TicketDto
{
    public required Guid Id { get; init; }
    public required int TicketNumber { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required TicketStatus Status { get; init; }
    public required TicketPriority Priority { get; init; }
    public required Guid CreatedById { get; init; }
    public Guid? AssigneeId { get; init; }
    public DateTime? DueAt { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime UpdatedAt { get; init; }
    public DateTime? ResolvedAt { get; init; }
    public DateTime? ClosedAt { get; init; }
}

public record UpdateTicketDto
{
    public string? Title { get; init; }
    public string? Description { get; init; }
    public TicketPriority? Priority { get; init; }
    public DateTime? DueAt { get; init; }
}

public record TransitionTicketDto
{
    public required TicketStatus NewStatus { get; init; }
}

public record AssignTicketDto
{
    public Guid? AssigneeId { get; init; }
}
