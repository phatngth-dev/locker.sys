using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.AccessCredentials.Contracts;

namespace LockSys.Modules.AccessCredentials;

public static class ModuleRegistration
{
    public static IServiceCollection AddAccessCredentialsModule(this IServiceCollection services) => services;
}
