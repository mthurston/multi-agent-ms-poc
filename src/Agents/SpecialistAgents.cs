using Microsoft.Extensions.Logging;
using MultiAgentMsPoc.Kernel;

namespace MultiAgentMsPoc.Agents;

public class SpecialistAgent : BaseAgent
{
    public SpecialistAgent(
        ISemanticKernelSetup kernelSetup, 
        ILogger<SpecialistAgent> logger, 
        AgentPersona persona) 
        : base(kernelSetup, logger)
    {
        ConfigureFromPersona(persona);
    }

    public override async Task<string> ProcessAsync(string input, string? modelOverride = null)
    {
        // Specialist agents can add domain-specific processing here
        // For now, we'll use the base implementation
        return await base.ProcessAsync(input, modelOverride);
    }
}


