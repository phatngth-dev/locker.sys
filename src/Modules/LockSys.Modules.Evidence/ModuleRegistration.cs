using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Evidence.Contracts;

namespace LockSys.Modules.Evidence;

public static class ModuleRegistration
{
    public static IServiceCollection AddEvidenceModule(this IServiceCollection services) => services;
}
