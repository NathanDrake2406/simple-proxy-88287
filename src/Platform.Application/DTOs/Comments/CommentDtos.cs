using Platform.Domain.Enums;

namespace Platform.Application.DTOs.Comments;

public record CreateCommentDto
{
    public required string Body { get; init; }
    public bool IsInternal { get; init; }
}

public record CommentDto
{
    public required Guid Id { get; init; }
    public required Guid TicketId { get; init; }
    public required Guid AuthorId { get; init; }
    public required CommentAuthorType AuthorType { get; init; }
    public required string Body { get; init; }
    public required bool IsInternal { get; init; }
    public required DateTime CreatedAt { get; init; }
}
