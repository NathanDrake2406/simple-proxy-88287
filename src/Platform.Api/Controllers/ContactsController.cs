using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Platform.Application.DTOs.Contacts;
using Platform.Domain.Entities;
using Platform.Infrastructure.Data;

namespace Platform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ContactsController> _logger;

    public ContactsController(ApplicationDbContext context, ILogger<ContactsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<ContactDto>>> List(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 30)
    {
        // For now, return all contacts without tenant filtering
        // Will add tenant context later
        var query = _context.Contacts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => 
                c.Name.Contains(search) || 
                (c.Email != null && c.Email.Contains(search)) ||
                (c.Company != null && c.Company.Contains(search)));
        }

        var contacts = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ContactDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Company = c.Company,
                Notes = c.Notes,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return Ok(contacts);
    }

    [HttpPost]
    public async Task<ActionResult<ContactDto>> Create([FromBody] CreateContactDto dto, [FromQuery] Guid organisationId)
    {
        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            OrganisationId = organisationId,
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Company = dto.Company,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created contact {ContactId} in organisation {OrganisationId}", 
            contact.Id, organisationId);

        var result = new ContactDto
        {
            Id = contact.Id,
            Name = contact.Name,
            Email = contact.Email,
            Phone = contact.Phone,
            Company = contact.Company,
            Notes = contact.Notes,
            CreatedAt = contact.CreatedAt
        };

        return CreatedAtAction(nameof(Get), new { id = contact.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ContactDto>> Get(Guid id)
    {
        var contact = await _context.Contacts
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contact == null)
        {
            return NotFound();
        }

        return new ContactDto
        {
            Id = contact.Id,
            Name = contact.Name,
            Email = contact.Email,
            Phone = contact.Phone,
            Company = contact.Company,
            Notes = contact.Notes,
            CreatedAt = contact.CreatedAt
        };
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<ContactDto>> Update(Guid id, [FromBody] UpdateContactDto dto)
    {
        var contact = await _context.Contacts
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contact == null)
        {
            return NotFound();
        }

        if (dto.Name != null) contact.Name = dto.Name;
        if (dto.Email != null) contact.Email = dto.Email;
        if (dto.Phone != null) contact.Phone = dto.Phone;
        if (dto.Company != null) contact.Company = dto.Company;
        if (dto.Notes != null) contact.Notes = dto.Notes;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated contact {ContactId}", contact.Id);

        return new ContactDto
        {
            Id = contact.Id,
            Name = contact.Name,
            Email = contact.Email,
            Phone = contact.Phone,
            Company = contact.Company,
            Notes = contact.Notes,
            CreatedAt = contact.CreatedAt
        };
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var contact = await _context.Contacts
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contact == null)
        {
            return NotFound();
        }

        _context.Contacts.Remove(contact);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted contact {ContactId}", contact.Id);

        return NoContent();
    }
}
