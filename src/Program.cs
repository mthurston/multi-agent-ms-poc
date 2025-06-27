using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using MultiAgentMsPoc.Kernel;
using MultiAgentMsPoc.Agents;
using MultiAgentMsPoc.CLI;
using Spectre.Console;

namespace MultiAgentMsPoc;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            AnsiConsole.Write(
                new FigletText("Multi-Agent MS POC")
                    .LeftJustified()
                    .Color(Color.Blue));

            AnsiConsole.MarkupLine($"[green]🤖⚡ Powered by Microsoft Semantic Kernel + Ollama[/]");
            AnsiConsole.WriteLine();

            // Build configuration from appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("config/appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .AddCommandLine(args)
                .Build();

            // Display configuration settings at startup
            DisplayConfigurationSettings(configuration);

            // Build host with enhanced logging configuration
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureLogging((context, logging) =>
                {
                    logging.ClearProviders();
                    logging.AddConsole();
                    
                    // Apply logging configuration from appsettings.json
                    logging.AddConfiguration(configuration.GetSection("Logging"));
                    
                    // Log the fact that we're using custom configuration
                    AnsiConsole.MarkupLine("[cyan]📋 Logging configuration loaded from appsettings.json[/]");
                })
                .ConfigureServices((context, services) =>
                {
                    // Use the configuration we just built instead of the default one
                    services.AddSingleton<IConfiguration>(configuration);
                    
                    // Register Semantic Kernel services with Ollama configuration
                    services.AddSemanticKernelServices(configuration);
                    
                    // Register agent services
                    services.AddAgentServices();
                    
                    // Register CLI services
                    services.AddCliServices();
                })
                .Build();

            // Get logger to demonstrate configuration is working
            var logger = host.Services.GetRequiredService<ILogger<Program>>();
            logger.LogInformation("🚀 Multi-Agent MS POC starting up...");
            logger.LogInformation("📁 Configuration loaded from: {ConfigPath}", Path.Combine(Directory.GetCurrentDirectory(), "config/appsettings.json"));
            
            // Parse command line arguments
            var cliHandler = host.Services.GetRequiredService<ICliHandler>();
            await cliHandler.HandleAsync(args);
        }
        catch (Exception ex)
        {
            AnsiConsole.WriteException(ex);
            Environment.Exit(1);
        }
    }

    private static void DisplayConfigurationSettings(IConfiguration configuration)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Blue)
            .AddColumn(new TableColumn("[bold]Setting[/]").Centered())
            .AddColumn(new TableColumn("[bold]Value[/]").Centered());

        // Application settings
        table.AddRow("[cyan]Application Name[/]", configuration["Application:Name"] ?? "Not set");
        table.AddRow("[cyan]Application Version[/]", configuration["Application:Version"] ?? "Not set");
        table.AddRow("[cyan]Debug Mode[/]", configuration["Application:EnableDebugMode"] ?? "Not set");
        
        // Ollama settings
        table.AddRow("[green]Ollama URL[/]", configuration["Ollama:BaseUrl"] ?? "Not set");
        table.AddRow("[green]Ollama Default Model[/]", configuration["Ollama:DefaultModel"] ?? "Not set");
        table.AddRow("[green]Ollama Timeout[/]", configuration["Ollama:TimeoutSeconds"] ?? "Not set");
        table.AddRow("[green]Ollama Max Retries[/]", configuration["Ollama:MaxRetries"] ?? "Not set");
        
        // Logging settings
        table.AddRow("[yellow]Default Log Level[/]", configuration["Logging:LogLevel:Default"] ?? "Not set");
        table.AddRow("[yellow]Microsoft Log Level[/]", configuration["Logging:LogLevel:Microsoft"] ?? "Not set");
        table.AddRow("[yellow]Semantic Kernel Log Level[/]", configuration["Logging:LogLevel:Microsoft.SemanticKernel"] ?? "Not set");

        AnsiConsole.Write(new Panel(table)
            .Header("⚙️ [bold blue]Configuration Settings from appsettings.json[/]")
            .BorderColor(Color.Blue));
        
        AnsiConsole.WriteLine();
    }
}
