using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Keys.Contracts;

namespace LockSys.Modules.Keys;

public static class ModuleRegistration
{
    public static IServiceCollection AddKeysModule(this IServiceCollection services) => services;
}
