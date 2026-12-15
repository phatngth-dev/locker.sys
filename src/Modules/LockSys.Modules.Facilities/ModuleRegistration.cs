using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Facilities.Contracts;

namespace LockSys.Modules.Facilities;

public static class ModuleRegistration
{
    public static IServiceCollection AddFacilitiesModule(this IServiceCollection services) => services;
}
