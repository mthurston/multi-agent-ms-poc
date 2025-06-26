using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using MultiAgentMsPoc.Kernel;
using SKKernel = Microsoft.SemanticKernel.Kernel;

namespace MultiAgentMsPoc.Agents;

public interface IBaseAgent
{
    string Name { get; }
    string DisplayName { get; }
    string Role { get; }
    string Instructions { get; }
    List<string> Capabilities { get; }
    Task<string> ProcessAsync(string input, string? modelOverride = null);
    Task InitializeAsync();
}

public class BaseAgent : IBaseAgent
{
    private readonly ISemanticKernelSetup _kernelSetup;
    private readonly ILogger<BaseAgent> _logger;
    private SKKernel? _kernel;

    public string Name { get; protected set; } = "base";
    public string DisplayName { get; protected set; } = "Base Agent";
    public string Role { get; protected set; } = "General purpose agent";
    public string Instructions { get; protected set; } = "You are a helpful AI assistant.";
    public List<string> Capabilities { get; protected set; } = new();

    public BaseAgent(ISemanticKernelSetup kernelSetup, ILogger<BaseAgent> logger)
    {
        _kernelSetup = kernelSetup;
        _logger = logger;
    }

    public virtual async Task InitializeAsync()
    {
        _logger.LogInformation("Initializing agent: {AgentName}", DisplayName);
        _kernel = await _kernelSetup.CreateKernelAsync();
        _logger.LogInformation("Agent {AgentName} initialized successfully", DisplayName);
    }

    public virtual async Task<string> ProcessAsync(string input, string? modelOverride = null)
    {
        if (_kernel == null)
        {
            await InitializeAsync();
        }

        _logger.LogInformation("Processing request for agent: {AgentName}", DisplayName);
        
        var chatCompletion = _kernel!.GetRequiredService<IChatCompletionService>();
        
        var chatHistory = new ChatHistory();
        chatHistory.AddSystemMessage(Instructions);
        chatHistory.AddUserMessage(input);

        try
        {
            var response = await chatCompletion.GetChatMessageContentAsync(chatHistory);
            return response.Content ?? "No response generated.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing request for agent: {AgentName}", DisplayName);
            return $"Error: {ex.Message}";
        }
    }

    protected void ConfigureFromPersona(AgentPersona persona)
    {
        Name = persona.Name;
        DisplayName = persona.DisplayName;
        Role = persona.Role;
        Instructions = persona.Instructions;
        Capabilities = persona.Capabilities?.ToList() ?? new List<string>();
    }
}

public class AgentPersona
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public string[]? Capabilities { get; set; }
}
