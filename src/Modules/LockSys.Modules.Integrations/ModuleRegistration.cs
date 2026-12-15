using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Integrations.Contracts;

namespace LockSys.Modules.Integrations;

public static class ModuleRegistration
{
    public static IServiceCollection AddIntegrationsModule(this IServiceCollection services) => services;
}
