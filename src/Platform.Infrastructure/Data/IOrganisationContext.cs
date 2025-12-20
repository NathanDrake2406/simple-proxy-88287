namespace Platform.Infrastructure.Data;

public interface IOrganisationContext
{
    Guid? GetCurrentOrganisationId();
}
