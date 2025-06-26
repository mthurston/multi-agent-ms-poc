using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MultiAgentMsPoc.Kernel;

namespace MultiAgentMsPoc.Agents;

public interface IAgentManager
{
    Task InitializeAsync();
    Task<IBaseAgent> GetAgentAsync(string agentName);
    Task<IBaseAgent> GetDefaultAgentAsync();
    IEnumerable<AgentPersona> GetAvailableAgents();
    Task<string> ProcessRequestAsync(string agentName, string input, string? modelOverride = null);
}

public class AgentManager : IAgentManager
{
    private readonly IConfiguration _configuration;
    private readonly ISemanticKernelSetup _kernelSetup;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<AgentManager> _logger;
    private readonly Dictionary<string, IBaseAgent> _agents = new();
    private List<AgentPersona> _availablePersonas = new();

    public AgentManager(
        IConfiguration configuration, 
        ISemanticKernelSetup kernelSetup,
        ILoggerFactory loggerFactory,
        ILogger<AgentManager> logger)
    {
        _configuration = configuration;
        _kernelSetup = kernelSetup;
        _loggerFactory = loggerFactory;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        _logger.LogInformation("Initializing Agent Manager...");
        
        // Load agent personas from configuration
        var agentsConfig = _configuration.GetSection("agents");
        _availablePersonas = agentsConfig.Get<List<AgentPersona>>() ?? new List<AgentPersona>();
        
        _logger.LogInformation("Found {Count} agent personas", _availablePersonas.Count);

        // Create and initialize agents
        foreach (var persona in _availablePersonas)
        {
            var agent = CreateAgentFromPersona(persona);
            await agent.InitializeAsync();
            _agents[persona.Name] = agent;
        }

        _logger.LogInformation("Agent Manager initialized with {Count} agents", _agents.Count);
    }

    public Task<IBaseAgent> GetAgentAsync(string agentName)
    {
        if (_agents.TryGetValue(agentName, out var agent))
        {
            return Task.FromResult(agent);
        }

        throw new ArgumentException($"Agent '{agentName}' not found. Available agents: {string.Join(", ", _agents.Keys)}");
    }

    public Task<IBaseAgent> GetDefaultAgentAsync()
    {
        var defaultPersona = _availablePersonas.FirstOrDefault(p => p.IsDefault);
        if (defaultPersona != null)
        {
            return GetAgentAsync(defaultPersona.Name);
        }

        // Fallback to first agent if no default is specified
        if (_agents.Any())
        {
            return Task.FromResult(_agents.Values.First());
        }

        throw new InvalidOperationException("No agents available");
    }

    public IEnumerable<AgentPersona> GetAvailableAgents()
    {
        return _availablePersonas.AsReadOnly();
    }

    public async Task<string> ProcessRequestAsync(string agentName, string input, string? modelOverride = null)
    {
        var agent = await GetAgentAsync(agentName);
        return await agent.ProcessAsync(input, modelOverride);
    }

    private IBaseAgent CreateAgentFromPersona(AgentPersona persona)
    {
        _logger.LogDebug("Creating agent for persona: {PersonaName}", persona.Name);
        
        // For now, we'll use specialized agents based on the agent name
        // In the future, this could be more sophisticated with agent factories
        return persona.Name switch
        {
            "coordinator" => new CoordinatorAgent(_kernelSetup, _loggerFactory.CreateLogger<CoordinatorAgent>(), persona),
            "code-analyst" => new SpecialistAgent(_kernelSetup, _loggerFactory.CreateLogger<SpecialistAgent>(), persona),
            "proofreader" => new SpecialistAgent(_kernelSetup, _loggerFactory.CreateLogger<SpecialistAgent>(), persona),
            "fact-checker" => new SpecialistAgent(_kernelSetup, _loggerFactory.CreateLogger<SpecialistAgent>(), persona),
            "researcher" => new SpecialistAgent(_kernelSetup, _loggerFactory.CreateLogger<SpecialistAgent>(), persona),
            _ => new SpecialistAgent(_kernelSetup, _loggerFactory.CreateLogger<SpecialistAgent>(), persona)
        };
    }
}
