using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Maintenance.Contracts;

namespace LockSys.Modules.Maintenance;

public static class ModuleRegistration
{
    public static IServiceCollection AddMaintenanceModule(this IServiceCollection services) => services;
}
