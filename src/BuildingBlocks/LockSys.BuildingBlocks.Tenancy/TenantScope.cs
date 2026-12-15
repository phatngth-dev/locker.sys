namespace LockSys.BuildingBlocks.Tenancy;

/// <summary>
/// Tenant scope key carried by every aggregate table and every CMD, QRY,
/// and EVT payload (RUL-09). Platform-scope facts carry no tenant scope;
/// the three RUL-09 exceptions are recorded in the dependency rules.
/// </summary>
public readonly record struct TenantScope(string TenantId);

/// <summary>
/// Scoped access to the tenant resolved by the request entry order
/// (authentication, then tenant resolution, then the handler body).
/// Persistence adapters read this value to set the PostgreSQL RLS
/// session setting (<c>app.tenant_id</c>) per connection.
/// </summary>
public interface ITenantContext
{
    TenantScope? Current { get; }
}
