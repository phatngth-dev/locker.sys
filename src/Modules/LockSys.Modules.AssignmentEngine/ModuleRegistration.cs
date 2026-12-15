using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.AssignmentEngine.Contracts;

namespace LockSys.Modules.AssignmentEngine;

public static class ModuleRegistration
{
    public static IServiceCollection AddAssignmentEngineModule(this IServiceCollection services) => services;
}
