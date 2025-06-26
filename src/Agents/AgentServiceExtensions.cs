using Microsoft.Extensions.DependencyInjection;

namespace MultiAgentMsPoc.Agents;

public static class AgentServiceExtensions
{
    public static IServiceCollection AddAgentServices(this IServiceCollection services)
    {
        services.AddSingleton<IAgentManager, AgentManager>();
        services.AddSingleton<IBaseAgent, BaseAgent>();
        
        return services;
    }
}
