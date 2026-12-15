using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Tenants.Contracts;

namespace LockSys.Modules.Tenants;

public static class ModuleRegistration
{
    public static IServiceCollection AddTenantsModule(this IServiceCollection services) => services;
}
