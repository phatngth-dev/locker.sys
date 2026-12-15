using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Billing.Contracts;

namespace LockSys.Modules.Billing;

public static class ModuleRegistration
{
    public static IServiceCollection AddBillingModule(this IServiceCollection services) => services;
}
