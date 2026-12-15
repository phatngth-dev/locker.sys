using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.PricingPlans.Contracts;

namespace LockSys.Modules.PricingPlans;

public static class ModuleRegistration
{
    public static IServiceCollection AddPricingPlansModule(this IServiceCollection services) => services;
}
