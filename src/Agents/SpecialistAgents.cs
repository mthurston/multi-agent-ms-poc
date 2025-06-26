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

public class CoordinatorAgent : BaseAgent
{
    private readonly ILogger<CoordinatorAgent> _logger;

    public CoordinatorAgent(
        ISemanticKernelSetup kernelSetup, 
        ILogger<CoordinatorAgent> logger, 
        AgentPersona persona) 
        : base(kernelSetup, logger)
    {
        _logger = logger;
        ConfigureFromPersona(persona);
    }

    public override async Task<string> ProcessAsync(string input, string? modelOverride = null)
    {
        _logger.LogInformation("Coordinator processing request: {Input}", input.Substring(0, Math.Min(input.Length, 50)) + "...");
        
        // The coordinator can analyze the request and decide whether to:
        // 1. Handle it directly
        // 2. Route it to a specialist agent
        // 3. Create a multi-agent workflow
        
        // For now, we'll handle it directly but log the coordination aspect
        var enhancedInstructions = Instructions + 
            "\n\nIMPORTANT: If this request would benefit from specialist expertise (like code analysis, proofreading, fact-checking, or research), " +
            "mention which specialist agent would be best suited for this task and why. " +
            "Otherwise, handle the request directly with your general capabilities.";

        // Temporarily override instructions for this request
        var originalInstructions = Instructions;
        Instructions = enhancedInstructions;
        
        try
        {
            var response = await base.ProcessAsync(input, modelOverride);
            return response;
        }
        finally
        {
            Instructions = originalInstructions;
        }
    }
}
