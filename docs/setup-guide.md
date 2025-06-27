# Setup Guide

## Prerequisites

1. **.NET 8+ SDK** - Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
2. **Ollama** - Download from [ollama.com](https://ollama.com/)
3. **PowerShell** - For configuration generation (Windows built-in or PowerShell Core)

## Quick Start

### 1. Install Ollama Models
```powershell
# Install models - for example:
ollama pull deepseek-r1:1.5b    
ollama pull qwen3:latest        
ollama pull qwq:latest          

# Verify Ollama is running
ollama list
```

### 2. Generate Optimized Configuration

The project includes an intelligent configuration generator that automatically:
- **Detects your system performance** (RAM, CPU cores)
- **Analyzes model capabilities** using Ollama's API
- **Optimizes parameters** based on model type (thinking, code, creative, etc.)
- **Adjusts token limits** based on your hardware

```powershell
# Generate configuration with default Ollama server
.\scripts\Generate-OllamaConfig.ps1

# Or specify custom Ollama server
.\scripts\Generate-OllamaConfig.ps1 -BaseUrl "http://your-ollama-server:11434"
```

This will create an optimized `config/ollama-config.json` with:
- **Performance-tuned token limits** based on your system specs
- **Category-based parameter profiles** (thinking, code, creative, conversation, general)
- **Capability-driven model classification** using Ollama's model metadata

### 3. Build and Run
```powershell
# Navigate to the project directory
Set-Location multi-agent-ms-poc

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run in interactive mode
dotnet run

# Or run with specific model
dotnet run interactive --model=qwen3:latest

# Or start with a specific agent
dotnet run interactive --agent=code-analyst
```

### 3. Available Commands

In interactive mode:
- `/help` - Show available commands
- `/agents` - List available agents
- `/status` - Show current configuration
- `@agent-name` - Switch to different agent
- `/exit` - Quit the application

From command line:
- `dotnet run agents list` - Show available agents
- `dotnet run models list` - Show available models
- `dotnet run help` - Show help

## Configuration

The application uses intelligent JSON configuration files in the `config/` directory:

- **appsettings.json** - Main application settings
- **agent-personas.json** - Agent definitions and capabilities  
- **ollama-config.json** - Auto-generated optimized model configurations

### Configuration Generation Features

The `Generate-OllamaConfig.ps1` script provides:

#### System Performance Detection
- **High-end systems** (32GB+ RAM, 16+ cores): 1.5x token multiplier
- **Medium systems** (16GB+ RAM, 8+ cores): 1.0x token multiplier  
- **Low-end systems** (below thresholds): 0.7x token multiplier

#### Capability-Based Model Classification
Models are automatically categorized by analyzing their capabilities via Ollama API:
- **Thinking**: Reasoning models (DeepSeek R1, QwQ) - Low temperature (0.3), high tokens (8192+)
- **Code**: Programming models - Very low temperature (0.2), high tokens (6144+)
- **Creative**: Writing/brainstorming - High temperature (0.9), creative topP (0.95)
- **Conversation**: Chat models - Balanced settings for natural dialogue
- **General**: Default category - Balanced parameters for versatile use

#### Parameter Optimization
- **Temperature**: Controls response randomness (0.2-0.9 based on task type)
- **MaxTokens**: Adjusted for system performance and model capabilities
- **TopP**: Nucleus sampling tuned for coherence vs creativity balance

### Manual Configuration

You can also manually edit configurations:

```json
{
  "connectionSettings": {
    "baseUrl": "http://localhost:11434",
    "timeoutSeconds": 60,
    "retryAttempts": 3,
    "retryDelay": 1000
  },
  "models": [
    {
      "name": "deepseek-r1:1.5b",
      "displayName": "DeepSeek R1",
      "category": "thinking",
      "isDefault": true,
      "parameters": {
        "temperature": 0.3,
        "maxTokens": 8192,
        "topP": 0.8
      }
    }
  ]
}
```

## Troubleshooting

### Ollama Connection Issues
1. Ensure Ollama is running: `ollama serve`
2. Check the base URL in generated config or use custom URL: `.\scripts\Generate-OllamaConfig.ps1 -BaseUrl "http://your-server:11434"`
3. Verify models are installed: `ollama list`
4. Test model capabilities: `ollama show your-model-name`

### Configuration Generation Issues
1. **Memory detection showing 0 GB**: Script will try multiple methods (Get-ComputerInfo → WMI → CIM → 16GB default)
2. **API connection failures**: Script falls back to name-based model inference
3. **PowerShell execution policy**: Run `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser`

### Build Issues
1. Ensure .NET 8+ SDK is installed: `dotnet --version`
2. Clear NuGet cache: `dotnet nuget locals all --clear`
3. Restore packages: `dotnet restore`
4. Regenerate configuration: `.\scripts\Generate-OllamaConfig.ps1`

### Performance Optimization
- **Low-end systems**: Script automatically reduces token limits by 30%
- **High-end systems**: Script increases token limits by 50% for better context
- **Custom tuning**: Edit parameter profiles in the script for your specific needs

## Migration from Fast-Agent

This application provides similar functionality to fast-agent but with Microsoft technologies:

- **Interactive CLI** - Similar to `uv run fast-agent go`
- **Agent Specialization** - Similar to fast-agent decorators
- **Local Models** - Continues using Ollama for privacy
- **Enhanced Orchestration** - Powered by Semantic Kernel

The key difference is the underlying architecture using Microsoft Semantic Kernel for agent orchestration and improved multi-agent capabilities.
