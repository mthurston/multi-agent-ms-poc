using Microsoft.Extensions.DependencyInjection;

namespace MultiAgentMsPoc.CLI;

public static class CliServiceExtensions
{
    public static IServiceCollection AddCliServices(this IServiceCollection services)
    {
        services.AddSingleton<ICliHandler, CliHandler>();
        services.AddSingleton<IInteractiveSession, InteractiveSession>();
        
        return services;
    }
}
