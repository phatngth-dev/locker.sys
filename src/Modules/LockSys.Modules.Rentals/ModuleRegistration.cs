using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Rentals.Contracts;

namespace LockSys.Modules.Rentals;

public static class ModuleRegistration
{
    public static IServiceCollection AddRentalsModule(this IServiceCollection services) => services;
}
