using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MultiAgentMsPoc.Agents;
using Spectre.Console;

namespace MultiAgentMsPoc.CLI;

public interface ICliHandler
{
    Task HandleAsync(string[] args);
}

public class CliHandler : ICliHandler
{
    private readonly IConfiguration _configuration;
    private readonly IAgentManager _agentManager;
    private readonly IInteractiveSession _interactiveSession;
    private readonly ILogger<CliHandler> _logger;

    public CliHandler(
        IConfiguration configuration,
        IAgentManager agentManager,
        IInteractiveSession interactiveSession,
        ILogger<CliHandler> logger)
    {
        _configuration = configuration;
        _agentManager = agentManager;
        _interactiveSession = interactiveSession;
        _logger = logger;
    }

    public async Task HandleAsync(string[] args)
    {
        try
        {
            // Initialize agent manager
            await _agentManager.InitializeAsync();

            if (args.Length == 0)
            {
                // Default: Start interactive session
                await _interactiveSession.StartAsync();
                return;
            }

            // Parse command line arguments
            await HandleCommandLineArgs(args);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling CLI command");
            AnsiConsole.WriteException(ex);
        }
    }

    private async Task HandleCommandLineArgs(string[] args)
    {
        var command = args[0].ToLower();

        switch (command)
        {
            case "interactive":
            case "go":
                await HandleInteractiveCommand(args);
                break;
            
            case "agents":
                await HandleAgentsCommand(args);
                break;
            
            case "models":
                await HandleModelsCommand(args);
                break;
            
            case "configure":
                await HandleConfigureCommand();
                break;
            
            case "--help":
            case "-h":
            case "help":
                ShowHelp();
                break;
            
            default:
                AnsiConsole.MarkupLine($"[red]Unknown command: {command}[/]");
                ShowHelp();
                break;
        }
    }

    private async Task HandleInteractiveCommand(string[] args)
    {
        string? modelOverride = null;
        string? agentOverride = null;

        // Parse additional arguments
        for (int i = 1; i < args.Length; i++)
        {
            if (args[i].StartsWith("--model="))
            {
                modelOverride = args[i].Substring("--model=".Length);
            }
            else if (args[i].StartsWith("--agent="))
            {
                agentOverride = args[i].Substring("--agent=".Length);
            }
        }

        await _interactiveSession.StartAsync(modelOverride, agentOverride);
    }

    private async Task HandleAgentsCommand(string[] args)
    {
        if (args.Length > 1 && args[1] == "list")
        {
            var agents = _agentManager.GetAvailableAgents();
            
            var table = new Table();
            table.AddColumn("Name");
            table.AddColumn("Display Name");
            table.AddColumn("Role");
            table.AddColumn("Capabilities");

            foreach (var agent in agents)
            {
                table.AddRow(
                    agent.Name,
                    agent.DisplayName,
                    agent.Role,
                    string.Join(", ", agent.Capabilities ?? Array.Empty<string>())
                );
            }

            AnsiConsole.Write(table);
        }
        else
        {
            AnsiConsole.MarkupLine("[yellow]Usage: agents list[/]");
        }
        
        await Task.CompletedTask;
    }

    private async Task HandleModelsCommand(string[] args)
    {
        if (args.Length > 1 && args[1] == "list")
        {
            var modelsConfig = _configuration.GetSection("models");
            var models = modelsConfig.Get<List<ModelConfig>>() ?? new List<ModelConfig>();
            
            var table = new Table();
            table.AddColumn("Name");
            table.AddColumn("Display Name");
            table.AddColumn("Description");
            table.AddColumn("Default");

            foreach (var model in models)
            {
                table.AddRow(
                    model.Name,
                    model.DisplayName,
                    model.Description,
                    model.IsDefault ? "✓" : ""
                );
            }

            AnsiConsole.Write(table);
        }
        else
        {
            AnsiConsole.MarkupLine("[yellow]Usage: models list[/]");
        }
        
        await Task.CompletedTask;
    }

    private async Task HandleConfigureCommand()
    {
        AnsiConsole.MarkupLine("[blue]Configuration Setup[/]");
        AnsiConsole.WriteLine("This feature will be implemented in a future version.");
        await Task.CompletedTask;
    }

    private void ShowHelp()
    {
        AnsiConsole.MarkupLine("[bold blue]Multi-Agent Microsoft POC - Help[/]");
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[yellow]Usage:[/]");
        AnsiConsole.MarkupLine("  dotnet run                              [gray]# Start interactive session[/]");
        AnsiConsole.MarkupLine("  dotnet run interactive                  [gray]# Start interactive session[/]");
        AnsiConsole.MarkupLine("  dotnet run interactive --model=qwen3    [gray]# Use specific model[/]");
        AnsiConsole.MarkupLine("  dotnet run interactive --agent=coordinator [gray]# Start with specific agent[/]");
        AnsiConsole.MarkupLine("  dotnet run agents list                  [gray]# Show available agents[/]");
        AnsiConsole.MarkupLine("  dotnet run models list                  [gray]# Show available models[/]");
        AnsiConsole.MarkupLine("  dotnet run configure                    [gray]# Interactive configuration[/]");
        AnsiConsole.MarkupLine("  dotnet run help                         [gray]# Show this help[/]");
        AnsiConsole.WriteLine();
    }
}

public class ModelConfig
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}
