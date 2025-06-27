using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using SKKernel = Microsoft.SemanticKernel.Kernel;

namespace MultiAgentMsPoc.Kernel;

public static class SemanticKernelExtensions
{
    public static IServiceCollection AddSemanticKernelServices(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var ollamaConfig = configuration.GetSection("Ollama");
        var baseUrl = ollamaConfig["BaseUrl"] ?? "http://localhost:11434";
        var defaultModel = ollamaConfig["DefaultModel"] ?? "qwen3:latest";
        var timeoutSeconds = int.Parse(ollamaConfig["TimeoutSeconds"] ?? "30");
        var maxRetries = int.Parse(ollamaConfig["MaxRetries"] ?? "3");

        // Ensure we're using the OpenAI-compatible endpoint for Ollama
        var ollamaEndpoint = baseUrl.TrimEnd('/') + "/v1";

        // Log configuration being used
        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetService<ILogger<SemanticKernelSetup>>();
        logger?.LogInformation("🔧 Configuring Semantic Kernel with Ollama endpoint: {Endpoint}", ollamaEndpoint);
        logger?.LogInformation("🔧 Using model: {Model}, Timeout: {Timeout}s, Max Retries: {MaxRetries}", 
            defaultModel, timeoutSeconds, maxRetries);

        services.AddKernel()
            .AddOpenAIChatCompletion(
                modelId: defaultModel,
                apiKey: "not-used", // Ollama doesn't require API key
                httpClient: new HttpClient() { 
                    BaseAddress = new Uri(ollamaEndpoint),
                    Timeout = TimeSpan.FromSeconds(timeoutSeconds)
                });

        services.AddSingleton<ISemanticKernelSetup, SemanticKernelSetup>();
        
        return services;
    }
}

public interface ISemanticKernelSetup
{
    Task<SKKernel> CreateKernelAsync(string? modelOverride = null);
    Task<IChatCompletionService> GetChatCompletionServiceAsync(string? modelOverride = null);
}

public class SemanticKernelSetup : ISemanticKernelSetup
{
    private readonly IConfiguration _configuration;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SemanticKernelSetup> _logger;

    public SemanticKernelSetup(IConfiguration configuration, IServiceProvider serviceProvider, ILogger<SemanticKernelSetup> logger)
    {
        _configuration = configuration;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<SKKernel> CreateKernelAsync(string? modelOverride = null)
    {
        var ollamaConfig = _configuration.GetSection("Ollama");
        var baseUrl = ollamaConfig["BaseUrl"] ?? "http://localhost:11434";
        var model = modelOverride ?? ollamaConfig["DefaultModel"] ?? "qwen3:latest";
        var timeoutSeconds = int.Parse(ollamaConfig["TimeoutSeconds"] ?? "30");
        var maxRetries = int.Parse(ollamaConfig["MaxRetries"] ?? "3");

        // Ensure we're using the OpenAI-compatible endpoint for Ollama
        var ollamaEndpoint = baseUrl.TrimEnd('/') + "/v1";

        _logger.LogInformation("🔧 Creating Semantic Kernel with Ollama endpoint: {Endpoint}, Model: {Model}", 
            ollamaEndpoint, model);
        _logger.LogInformation("🔧 Configuration: Timeout={Timeout}s, MaxRetries={MaxRetries}", 
            timeoutSeconds, maxRetries);

        var kernelBuilder = SKKernel.CreateBuilder();
        
        try
        {
            kernelBuilder.AddOpenAIChatCompletion(
                modelId: model,
                apiKey: "not-used",
                httpClient: new HttpClient() { 
                    BaseAddress = new Uri(ollamaEndpoint),
                    Timeout = TimeSpan.FromSeconds(timeoutSeconds)
                });

            var kernel = kernelBuilder.Build();
            
            // Add any plugins here in the future
            await Task.CompletedTask;
            
            _logger.LogInformation("✅ Semantic Kernel created successfully with configuration from appsettings.json");
            return kernel;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to create Semantic Kernel. Ensure Ollama is running at {Endpoint} and model {Model} is available", 
                ollamaEndpoint, model);
            throw;
        }
    }

    public async Task<IChatCompletionService> GetChatCompletionServiceAsync(string? modelOverride = null)
    {
        var kernel = await CreateKernelAsync(modelOverride);
        return kernel.GetRequiredService<IChatCompletionService>();
    }
}
