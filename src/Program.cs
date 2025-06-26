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

            // Build configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("config/appsettings.json", optional: false)
                .Build();

            // Build host
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    // Use the configuration we just built instead of the default one
                    services.AddSingleton<IConfiguration>(configuration);
                    services.AddLogging(builder => builder.AddConsole());
                    
                    // Register Semantic Kernel services
                    services.AddSemanticKernelServices(configuration);
                    
                    // Register agent services
                    services.AddAgentServices();
                    
                    // Register CLI services
                    services.AddCliServices();
                })
                .Build();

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
}
