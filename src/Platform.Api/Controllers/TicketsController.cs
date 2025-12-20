using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Platform.Application.DTOs.Tickets;
using Platform.Application.DTOs.Comments;
using Platform.Domain.Entities;
using Platform.Domain.Enums;
using Platform.Infrastructure.Data;

namespace Platform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ApplicationDbContext context, ILogger<TicketsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<TicketDto>>> List(
        [FromQuery] TicketStatus? status = null,
        [FromQuery] Guid? assigneeId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 30)
    {
        var query = _context.Tickets.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        if (assigneeId.HasValue)
        {
            query = query.Where(t => t.AssigneeId == assigneeId.Value);
        }

        var tickets = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TicketDto
            {
                Id = t.Id,
                TicketNumber = t.TicketNumber,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                CreatedById = t.CreatedById,
                AssigneeId = t.AssigneeId,
                DueAt = t.DueAt,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                ResolvedAt = t.ResolvedAt,
                ClosedAt = t.ClosedAt
            })
            .ToListAsync();

        return Ok(tickets);
    }

    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create(
        [FromBody] CreateTicketDto dto, 
        [FromQuery] Guid organisationId,
        [FromQuery] Guid createdById)
    {
        // Get next ticket number for this organisation
        var maxTicketNumber = await _context.Tickets
            .Where(t => t.OrganisationId == organisationId)
            .MaxAsync(t => (int?)t.TicketNumber) ?? 0;

        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            OrganisationId = organisationId,
            TicketNumber = maxTicketNumber + 1,
            Title = dto.Title,
            Description = dto.Description,
            Status = TicketStatus.Open,
            Priority = dto.Priority,
            CreatedById = createdById,
            AssigneeId = dto.AssigneeId,
            DueAt = dto.DueAt,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created ticket {TicketId} (#{TicketNumber}) in organisation {OrganisationId}", 
            ticket.Id, ticket.TicketNumber, organisationId);

        var result = MapToDto(ticket);
        return CreatedAtAction(nameof(Get), new { id = ticket.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketDto>> Get(Guid id)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return NotFound();
        }

        return MapToDto(ticket);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<TicketDto>> Update(Guid id, [FromBody] UpdateTicketDto dto)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return NotFound();
        }

        if (dto.Title != null) ticket.Title = dto.Title;
        if (dto.Description != null) ticket.Description = dto.Description;
        if (dto.Priority.HasValue) ticket.Priority = dto.Priority.Value;
        if (dto.DueAt.HasValue) ticket.DueAt = dto.DueAt;

        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated ticket {TicketId}", ticket.Id);

        return MapToDto(ticket);
    }

    [HttpPost("{id}/assign")]
    public async Task<ActionResult<TicketDto>> Assign(Guid id, [FromBody] AssignTicketDto dto)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return NotFound();
        }

        ticket.Assign(dto.AssigneeId);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Assigned ticket {TicketId} to {AssigneeId}", ticket.Id, dto.AssigneeId);

        return MapToDto(ticket);
    }

    [HttpPost("{id}/transition")]
    public async Task<ActionResult<TicketDto>> Transition(Guid id, [FromBody] TransitionTicketDto dto)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return NotFound();
        }

        try
        {
            ticket.Transition(dto.NewStatus);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Transitioned ticket {TicketId} to status {Status}", 
                ticket.Id, dto.NewStatus);

            return MapToDto(ticket);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/comments")]
    public async Task<ActionResult<CommentDto>> AddComment(
        Guid id, 
        [FromBody] CreateCommentDto dto,
        [FromQuery] Guid authorId,
        [FromQuery] CommentAuthorType authorType = CommentAuthorType.Member)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return NotFound();
        }

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            TicketId = id,
            AuthorId = authorId,
            AuthorType = authorType,
            Body = dto.Body,
            IsInternal = dto.IsInternal,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Added comment {CommentId} to ticket {TicketId}", 
            comment.Id, id);

        var result = new CommentDto
        {
            Id = comment.Id,
            TicketId = comment.TicketId,
            AuthorId = comment.AuthorId,
            AuthorType = comment.AuthorType,
            Body = comment.Body,
            IsInternal = comment.IsInternal,
            CreatedAt = comment.CreatedAt
        };

        return Ok(result);
    }

    [HttpPost("{id}/contacts")]
    public async Task<IActionResult> LinkContact(Guid id, [FromQuery] Guid contactId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return NotFound("Ticket not found");
        }

        var contact = await _context.Contacts
            .FirstOrDefaultAsync(c => c.Id == contactId);

        if (contact == null)
        {
            return NotFound("Contact not found");
        }

        var existing = await _context.TicketContacts
            .AnyAsync(tc => tc.TicketId == id && tc.ContactId == contactId);

        if (existing)
        {
            return Conflict(new { message = "Contact already linked to ticket" });
        }

        var ticketContact = new TicketContact
        {
            TicketId = id,
            ContactId = contactId,
            LinkedAt = DateTime.UtcNow
        };

        _context.TicketContacts.Add(ticketContact);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Linked contact {ContactId} to ticket {TicketId}", 
            contactId, id);

        return Ok();
    }

    [HttpDelete("{id}/contacts/{contactId}")]
    public async Task<IActionResult> UnlinkContact(Guid id, Guid contactId)
    {
        var ticketContact = await _context.TicketContacts
            .FirstOrDefaultAsync(tc => tc.TicketId == id && tc.ContactId == contactId);

        if (ticketContact == null)
        {
            return NotFound();
        }

        _context.TicketContacts.Remove(ticketContact);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Unlinked contact {ContactId} from ticket {TicketId}", 
            contactId, id);

        return NoContent();
    }

    private static TicketDto MapToDto(Ticket ticket)
    {
        return new TicketDto
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedById = ticket.CreatedById,
            AssigneeId = ticket.AssigneeId,
            DueAt = ticket.DueAt,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            ResolvedAt = ticket.ResolvedAt,
            ClosedAt = ticket.ClosedAt
        };
    }
}
