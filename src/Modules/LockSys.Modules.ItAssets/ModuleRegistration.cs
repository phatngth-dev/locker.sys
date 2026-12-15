using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.ItAssets.Contracts;

namespace LockSys.Modules.ItAssets;

public static class ModuleRegistration
{
    public static IServiceCollection AddItAssetsModule(this IServiceCollection services) => services;
}
