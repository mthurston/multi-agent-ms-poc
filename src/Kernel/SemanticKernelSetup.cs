using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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

        services.AddKernel()
            .AddOpenAIChatCompletion(
                modelId: defaultModel,
                apiKey: "not-used", // Ollama doesn't require API key
                httpClient: new HttpClient() { BaseAddress = new Uri(baseUrl) });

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

    public SemanticKernelSetup(IConfiguration configuration, IServiceProvider serviceProvider)
    {
        _configuration = configuration;
        _serviceProvider = serviceProvider;
    }

    public async Task<SKKernel> CreateKernelAsync(string? modelOverride = null)
    {
        var ollamaConfig = _configuration.GetSection("Ollama");
        var baseUrl = ollamaConfig["BaseUrl"] ?? "http://localhost:11434";
        var model = modelOverride ?? ollamaConfig["DefaultModel"] ?? "qwen3:latest";

        var kernelBuilder = SKKernel.CreateBuilder();
        
        kernelBuilder.AddOpenAIChatCompletion(
            modelId: model,
            apiKey: "not-used",
            httpClient: new HttpClient() { BaseAddress = new Uri(baseUrl) });

        var kernel = kernelBuilder.Build();
        
        // Add any plugins here in the future
        await Task.CompletedTask;
        
        return kernel;
    }

    public async Task<IChatCompletionService> GetChatCompletionServiceAsync(string? modelOverride = null)
    {
        var kernel = await CreateKernelAsync(modelOverride);
        return kernel.GetRequiredService<IChatCompletionService>();
    }
}
