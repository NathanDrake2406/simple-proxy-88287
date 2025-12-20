using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Platform.Application.DTOs.Organisations;
using Platform.Domain.Entities;
using Platform.Infrastructure.Data;

namespace Platform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganisationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrganisationsController> _logger;

    public OrganisationsController(ApplicationDbContext context, ILogger<OrganisationsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<OrganisationDto>> Create([FromBody] CreateOrganisationDto dto)
    {
        // Check if slug is already taken
        if (await _context.Organisations.AnyAsync(o => o.Slug == dto.Slug))
        {
            return Conflict(new { message = "Organisation slug already exists" });
        }

        var organisation = new Organisation
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Slug = dto.Slug,
            CreatedAt = DateTime.UtcNow
        };

        _context.Organisations.Add(organisation);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created organisation {OrganisationId} with slug {Slug}", 
            organisation.Id, organisation.Slug);

        var result = new OrganisationDto
        {
            Id = organisation.Id,
            Name = organisation.Name,
            Slug = organisation.Slug,
            CreatedAt = organisation.CreatedAt
        };

        return CreatedAtAction(nameof(Get), new { id = organisation.Id }, result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrganisationDto>> Get(Guid id)
    {
        var organisation = await _context.Organisations
            .FirstOrDefaultAsync(o => o.Id == id);

        if (organisation == null)
        {
            return NotFound();
        }

        return new OrganisationDto
        {
            Id = organisation.Id,
            Name = organisation.Name,
            Slug = organisation.Slug,
            CreatedAt = organisation.CreatedAt
        };
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<OrganisationDto>> Update(Guid id, [FromBody] UpdateOrganisationDto dto)
    {
        var organisation = await _context.Organisations
            .FirstOrDefaultAsync(o => o.Id == id);

        if (organisation == null)
        {
            return NotFound();
        }

        if (dto.Name != null)
        {
            organisation.Name = dto.Name;
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated organisation {OrganisationId}", organisation.Id);

        return new OrganisationDto
        {
            Id = organisation.Id,
            Name = organisation.Name,
            Slug = organisation.Slug,
            CreatedAt = organisation.CreatedAt
        };
    }
}
