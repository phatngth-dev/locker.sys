using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.IdentityUsers.Contracts;

namespace LockSys.Modules.IdentityUsers;

public static class ModuleRegistration
{
    public static IServiceCollection AddIdentityUsersModule(this IServiceCollection services) => services;
}
