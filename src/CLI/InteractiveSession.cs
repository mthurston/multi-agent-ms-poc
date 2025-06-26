using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MultiAgentMsPoc.Agents;
using Spectre.Console;

namespace MultiAgentMsPoc.CLI;

public interface IInteractiveSession
{
    Task StartAsync(string? modelOverride = null, string? agentOverride = null);
}

public class InteractiveSession : IInteractiveSession
{
    private readonly IConfiguration _configuration;
    private readonly IAgentManager _agentManager;
    private readonly ILogger<InteractiveSession> _logger;
    private IBaseAgent? _currentAgent;
    private string _currentModelOverride = string.Empty;

    public InteractiveSession(
        IConfiguration configuration,
        IAgentManager agentManager,
        ILogger<InteractiveSession> logger)
    {
        _configuration = configuration;
        _agentManager = agentManager;
        _logger = logger;
    }

    public async Task StartAsync(string? modelOverride = null, string? agentOverride = null)
    {
        try
        {
            // Set initial agent
            _currentAgent = string.IsNullOrEmpty(agentOverride) 
                ? await _agentManager.GetDefaultAgentAsync()
                : await _agentManager.GetAgentAsync(agentOverride);

            _currentModelOverride = modelOverride ?? string.Empty;

            // Show welcome message
            ShowWelcomeMessage();

            // Main interaction loop
            await RunInteractionLoop();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in interactive session");
            AnsiConsole.WriteException(ex);
        }
    }

    private void ShowWelcomeMessage()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[green]Type /help for commands, @agent to switch agent, /exit to quit.[/]");
        
        var modelInfo = string.IsNullOrEmpty(_currentModelOverride) 
            ? _configuration["Ollama:DefaultModel"] ?? "default"
            : _currentModelOverride;
            
        AnsiConsole.MarkupLine($"[gray]Powered by: Microsoft Semantic Kernel + Ollama ({modelInfo})[/]");
        AnsiConsole.WriteLine();
    }

    private async Task RunInteractionLoop()
    {
        while (true)
        {
            try
            {
                // Show current agent prompt
                var agentName = _currentAgent?.Name ?? "unknown";
                var prompt = $"[bold blue]** {agentName} **[/] > ";
                
                var input = AnsiConsole.Ask<string>(prompt);

                // Handle special commands
                if (await HandleSpecialCommands(input))
                {
                    continue;
                }

                // Process user input with current agent
                await ProcessUserInput(input);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in interaction loop");
                AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
            }
        }
    }

    private async Task<bool> HandleSpecialCommands(string input)
    {
        var command = input.Trim().ToLower();

        switch (command)
        {
            case "/exit":
            case "/quit":
                AnsiConsole.MarkupLine("[yellow]Goodbye! 👋[/]");
                Environment.Exit(0);
                return true;

            case "/help":
                ShowInteractiveHelp();
                return true;

            case "/agents":
                await ShowAvailableAgents();
                return true;

            case "/clear":
                AnsiConsole.Clear();
                ShowWelcomeMessage();
                return true;

            case "/status":
                ShowStatus();
                return true;

            default:
                // Check for agent switching (@agent-name)
                if (input.StartsWith("@"))
                {
                    await HandleAgentSwitch(input);
                    return true;
                }
                break;
        }

        return false;
    }

    private async Task HandleAgentSwitch(string input)
    {
        var agentName = input.Substring(1).Trim();
        
        try
        {
            _currentAgent = await _agentManager.GetAgentAsync(agentName);
            AnsiConsole.MarkupLine($"[green]Switched to agent: {_currentAgent.DisplayName}[/]");
        }
        catch (ArgumentException ex)
        {
            AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
            await ShowAvailableAgents();
        }
    }

    private async Task ProcessUserInput(string input)
    {
        if (_currentAgent == null)
        {
            AnsiConsole.MarkupLine("[red]No agent available[/]");
            return;
        }

        // Show typing indicator
        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("green"))
            .StartAsync($"[green]{_currentAgent.DisplayName} is thinking...[/]", async ctx =>
            {
                try
                {
                    var response = await _currentAgent.ProcessAsync(input, 
                        string.IsNullOrEmpty(_currentModelOverride) ? null : _currentModelOverride);
                    
                    ctx.Status($"[green]Response ready![/]");
                    await Task.Delay(500); // Brief pause before showing response
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing user input");
                    throw;
                }
            });

        // Get and display the response
        var finalResponse = await _currentAgent.ProcessAsync(input, 
            string.IsNullOrEmpty(_currentModelOverride) ? null : _currentModelOverride);

        // Create a panel for the response
        var panel = new Panel(finalResponse)
            .Header($"[bold green]{_currentAgent.DisplayName}[/]")
            .BorderColor(Color.Green)
            .Padding(1, 0);

        AnsiConsole.Write(panel);
        AnsiConsole.WriteLine();
    }

    private void ShowInteractiveHelp()
    {
        var table = new Table()
            .AddColumn("Command")
            .AddColumn("Description");

        table.AddRow("/help", "Show this help message");
        table.AddRow("/exit, /quit", "Exit the application");
        table.AddRow("/agents", "List available agents");
        table.AddRow("/clear", "Clear the screen");
        table.AddRow("/status", "Show current status");
        table.AddRow("@agent-name", "Switch to a different agent");

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }

    private async Task ShowAvailableAgents()
    {
        var agents = _agentManager.GetAvailableAgents();
        
        var table = new Table()
            .AddColumn("Name")
            .AddColumn("Display Name")
            .AddColumn("Role");

        foreach (var agent in agents)
        {
            var nameStyle = agent.Name == _currentAgent?.Name ? "[bold green]" : "";
            var nameEndStyle = agent.Name == _currentAgent?.Name ? "[/]" : "";
            
            table.AddRow(
                $"{nameStyle}@{agent.Name}{nameEndStyle}",
                $"{nameStyle}{agent.DisplayName}{nameEndStyle}",
                $"{nameStyle}{agent.Role}{nameEndStyle}"
            );
        }

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
        await Task.CompletedTask;
    }

    private void ShowStatus()
    {
        var table = new Table()
            .AddColumn("Property")
            .AddColumn("Value");

        table.AddRow("Current Agent", _currentAgent?.DisplayName ?? "None");
        table.AddRow("Model Override", string.IsNullOrEmpty(_currentModelOverride) ? "None" : _currentModelOverride);
        table.AddRow("Default Model", _configuration["Ollama:DefaultModel"] ?? "Unknown");
        table.AddRow("Ollama URL", _configuration["Ollama:BaseUrl"] ?? "Unknown");

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }
}
