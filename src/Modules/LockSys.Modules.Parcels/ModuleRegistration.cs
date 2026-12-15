using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Parcels.Contracts;

namespace LockSys.Modules.Parcels;

public static class ModuleRegistration
{
    public static IServiceCollection AddParcelsModule(this IServiceCollection services) => services;
}
