using Microsoft.Extensions.DependencyInjection;
using LockSys.Modules.Notifications.Contracts;

namespace LockSys.Modules.Notifications;

public static class ModuleRegistration
{
    public static IServiceCollection AddNotificationsModule(this IServiceCollection services) => services;
}
