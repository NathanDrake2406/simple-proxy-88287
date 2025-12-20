using Microsoft.EntityFrameworkCore;
using Platform.Domain.Entities;
using Platform.Domain.Interfaces;

namespace Platform.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private readonly IOrganisationContext? _organisationContext;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IOrganisationContext? organisationContext = null)
        : base(options)
    {
        _organisationContext = organisationContext;
    }

    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketContact> TicketContacts => Set<TicketContact>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Apply global query filters for multi-tenancy
        var orgId = _organisationContext?.GetCurrentOrganisationId();
        if (orgId.HasValue)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(IOrgScoped).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "e");
                    var property = System.Linq.Expressions.Expression.Property(parameter, nameof(IOrgScoped.OrganisationId));
                    var orgIdConstant = System.Linq.Expressions.Expression.Constant(orgId.Value);
                    var equality = System.Linq.Expressions.Expression.Equal(property, orgIdConstant);
                    var lambda = System.Linq.Expressions.Expression.Lambda(equality, parameter);
                    
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
        }
    }
}
