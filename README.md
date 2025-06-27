# Multi-Agent AI System 🤖⚡

An intelligent multi-agent AI system built with **Microsoft Semantic Kernel** that automatically optimizes AI model configurations based on your system performance and creates specialized AI agents for different tasks.  

**Personal Note:** This is a follow on experiment of [mthurston/fast-agent-poc](https://github.com/mthurston/fast-agent-poc) for poc development of multi-agent systems using [evalstate/fast-agent](https://github.com/evalstate/fast-agent).

## 🎯 What This Application Does

This repository provides instructions on building and configuring a .NET application which:

- **Automatically detects your system capabilities** and optimizes AI model performance accordingly
- **Analyzes AI model capabilities** using Ollama's API to categorize models by their strengths
- **Creates specialized AI agents** for different tasks (reasoning, coding, creative writing, conversation)
- **Provides an interactive CLI interface** for seamless AI conversations
- **Runs entirely locally** using Ollama for privacy and control

## ✨ Key Features

### 🔧 **Intelligent Configuration**
- **System Performance Detection**: Automatically detects RAM, CPU cores, and adjusts token limits
- **Model Capability Analysis**: Uses Ollama API to understand what each model excels at
- **Optimized Parameters**: Sets temperature, token limits, and sampling based on model type and system specs
- **Multiple Fallback Methods**: Robust system detection with graceful degradation

### 🤖 **Specialized AI Agents**
- **Thinking Agents**: Optimized for reasoning and analytical tasks (low temperature, high tokens)
- **Code Agents**: Specialized for programming tasks (very low temperature, precise responses)
- **Creative Agents**: Tuned for writing and brainstorming (high temperature, creative sampling)
- **Conversation Agents**: Balanced for natural dialogue and chat
- **General Agents**: Versatile for mixed-purpose tasks

### 🎮 **Interactive Experience**
- **Real-time CLI Interface**: Engage with AI agents through an intuitive command-line interface
- **Agent Switching**: Easily switch between different specialized agents
- **Model Selection**: Choose from automatically configured models based on your hardware
- **Performance Monitoring**: See real-time statistics and optimization in action

## 🚀 Getting Started

### Prerequisites
- **.NET 8+ SDK** - For running the application
- **Ollama** - For local AI model hosting
- **PowerShell (Optional)** - For intelligent configuration generation

### Quick Setup

1. **Install AI Models**
```powershell
# Install recommended models
ollama pull deepseek-r1:1.5b    # Reasoning and analysis
ollama pull qwen3:latest        # General purpose
ollama pull qwq:latest          # Specialized reasoning
```

2. **Generate Optimized Configuration**
```powershell
# Auto-detect system and configure models
.\scripts\Generate-OllamaConfig.ps1

# Or specify custom Ollama server
.\scripts\Generate-OllamaConfig.ps1 -BaseUrl "http://your-server:11434"
```

3. **Run the Application**
```powershell
# Start interactive session
dotnet run

# Or specify a particular model
dotnet run --model deepseek-r1:1.5b
```

## 💡 How It Works

> **Notice:**  
> This section is a work in progress. Ongoing research aims to improve the approach for interpreting model capabilities and supporting logic overrides. Future updates will expand and refine these features as development continues.

### System Performance Optimization
The application automatically classifies your system:
- **High-end** (32GB+ RAM, 16+ cores): 1.5x token multiplier for complex tasks
- **Medium** (16GB+ RAM, 8+ cores): Standard performance
- **Low-end** (below thresholds): 0.7x token multiplier for efficiency

### Model Categorization
Using Ollama's API, the system analyzes each model's capabilities:
- **Thinking Models**: Get parameters optimized for reasoning (temp: 0.3, tokens: 8192+)
- **Code Models**: Configured for precise programming assistance (temp: 0.2, tokens: 6144+)
- **Creative Models**: Tuned for writing and brainstorming (temp: 0.9, topP: 0.95)
- **Conversation Models**: Balanced for natural dialogue (temp: 0.6, tokens: 3072)

### Intelligent Parameter Tuning
- **Temperature**: Controls response creativity (0.2-0.9 based on task type)
- **Token Limits**: Adjusted for both model capabilities and system performance
- **TopP Sampling**: Optimized for coherence vs creativity balance

## 🛠️ Technology Stack

- **[Microsoft Semantic Kernel](https://github.com/microsoft/semantic-kernel)** - AI orchestration and conversation management
- **[Ollama](https://ollama.com/)** - Local AI model runtime for privacy and performance
- **C# (.NET 8+)** - Modern, cross-platform application framework
- **PowerShell** - Scripting for Quality of Life file creation.

## 📁 Project Structure

```
multi-agent-ms-poc/
├── src/
│   ├── Agents/                       # AI agent implementations
│   │   ├── BaseAgent.cs              
│   │   ├── SpecialistAgents.cs       # Task-specific
│   │   └── CoordinatorAgent.cs       # Orchestration
│   ├── Kernel/
│   │   └── SemanticKernelSetup.cs    
│   ├── CLI/
│   │   ├── CliHandler.cs             
│   │   └── InteractiveSession.cs     # conversation management
│   └── Program.cs                    
├── config/
│   ├── appsettings.json              # Application settings
│   ├── agent-personas.json           # Agent personality definitions
│   └── ollama-config.json            # Auto-generated model configurations
├── scripts/
│   └── Generate-OllamaConfig.ps1     # generates ollama-config.json
└── docs/
    └── setup-guide.md                # Detailed setup instructions
```

## 🔒 Privacy & Local Execution

This application runs entirely on your local machine:
- **No cloud dependencies** - All AI processing happens locally via Ollama
- **Your data stays private** - No information is sent to external services
- **Full control** - You manage which models are installed and used
- **Offline capable** - Works without internet connection once models are downloaded

## 🤝 Contributing

This project welcomes contributions! Whether you're interested in:
- Applying model parameters within prompt logic
- Avoiding model bailouts dynamically based on model parameters defined 
- Adding new agent types
- Improving system performance detection
- Enhancing the CLI experience
- Optimizing model configurations

### 🙏 Please feel free to submit issues and pull requests.
