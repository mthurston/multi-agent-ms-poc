# Setup Guide

## Prerequisites

1. **.NET 8+ SDK** - Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
2. **Ollama** - Download from [ollama.com](https://ollama.com/)

## Quick Start

### 1. Install Ollama Models
```bash
# Install a model (this may take a few minutes)
ollama pull qwen3:latest

# Verify Ollama is running
ollama list
```

### 2. Build and Run
```bash
# Navigate to the project directory
cd multi-agent-ms-poc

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

The application uses JSON configuration files in the `config/` directory:

- **appsettings.json** - Main application settings
- **agent-personas.json** - Agent definitions and capabilities
- **ollama-config.json** - Model configurations

## Troubleshooting

### Ollama Connection Issues
1. Ensure Ollama is running: `ollama serve`
2. Check the base URL in `config/appsettings.json`
3. Verify the model is installed: `ollama list`

### Build Issues
1. Ensure .NET 8+ SDK is installed: `dotnet --version`
2. Clear NuGet cache: `dotnet nuget locals all --clear`
3. Restore packages: `dotnet restore`

## Migration from Fast-Agent

This application provides similar functionality to fast-agent but with Microsoft technologies:

- **Interactive CLI** - Similar to `uv run fast-agent go`
- **Agent Specialization** - Similar to fast-agent decorators
- **Local Models** - Continues using Ollama for privacy
- **Enhanced Orchestration** - Powered by Semantic Kernel

The key difference is the underlying architecture using Microsoft Semantic Kernel for agent orchestration and improved multi-agent capabilities.
