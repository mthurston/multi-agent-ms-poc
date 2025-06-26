# Multi-Agent Microsoft POC 🤖⚡

A proof-of-concept repository demonstrating the migration and enhancement of AI agent workflows using **Microsoft Semantic Kernel** and **Microsoft Autogen** technologies.

## 🎯 Project Purpose

This repository serves as a migration path from the existing [fast-agent POC](../fast-agent/) to a Microsoft-centric multi-agent architecture. The primary objectives are:

- **Technology Migration**: Convert existing fast-agent workflows to leverage Microsoft Semantic Kernel for orchestration and plugin management
- **Multi-Agent Architecture**: Implement Microsoft Autogen for sophisticated multi-agent conversations and collaborative problem-solving
- **Enterprise Integration**: Align with Microsoft's AI ecosystem for better enterprise compatibility and support
- **Enhanced Capabilities**: Leverage advanced features like automatic function calling, conversation management, and agent specialization
- **Cloud-Native Design**: Prepare for seamless integration with Azure AI services and Microsoft 365 Copilot ecosystem

## 🚀 Migration Path Forward

### Phase 1: Foundation Setup
- [ ] **Environment Setup**
  - Install Microsoft Semantic Kernel SDK for C#/.NET
  - Configure Autogen framework for .NET
  - Set up Azure OpenAI or OpenAI integration
  - Establish development environment with .NET 8+ and proper dependencies

- [ ] **Core Architecture Migration**
  - Convert existing FastAgent decorator patterns to Semantic Kernel functions and plugins
  - Implement Semantic Kernel's planning and orchestration capabilities in C#
  - Migrate MCP server integrations to Semantic Kernel plugins using .NET connectors

### Phase 2: Multi-Agent Implementation
- [ ] **Autogen Integration**
  - Design agent personas and specializations
  - Implement conversational agents using Autogen's GroupChat
  - Set up agent-to-agent communication patterns
  - Establish human-in-the-loop workflows

- [ ] **Workflow Conversion**
  - Migrate existing workflow patterns:
    - `chaining.py` → Sequential agent conversations
    - `parallel.py` → Concurrent agent execution
    - `router.py` → Agent selection and routing logic
    - `orchestrator.py` → Multi-agent coordination
    - `evaluator.py` → Quality assessment agents

### Phase 3: Enhanced Features
- [ ] **Advanced Capabilities**
  - Implement persistent conversation memory
  - Add agent learning and adaptation mechanisms
  - Integrate with Microsoft Graph for enterprise data access
  - Enable real-time collaboration features

- [ ] **Enterprise Integration**
  - Azure AD authentication and authorization
  - Integration with Microsoft Teams and SharePoint
  - Compliance and security considerations
  - Scalability and performance optimization

### Phase 4: Production Readiness
- [ ] **Testing & Validation**
  - Comprehensive testing framework
  - Performance benchmarking against original implementation
  - Security assessment and penetration testing
  - User acceptance testing

- [ ] **Deployment & Monitoring**
  - Azure deployment configurations
  - Monitoring and observability setup
  - Documentation and user guides
  - Maintenance and update procedures

## 🛠️ Technology Stack

### Microsoft Technologies
- **[Microsoft Semantic Kernel](https://github.com/microsoft/semantic-kernel)** - AI orchestration and plugin framework (supports local deployment with Ollama)
- **[Microsoft Autogen](https://github.com/microsoft/autogen)** - Multi-agent conversation framework

### Supporting Technologies
- **C# (.NET 8+)** - Primary development language
- **[Ollama](https://ollama.com/)** - Local LLM runtime for privacy and performance (fully supported by Semantic Kernel)

## 📁 Planned Project Structure

```
multi-agent-ms-poc/
├── src/
│   ├── Agents/
│   │   ├── BaseAgent.cs              # Base agent implementation using Autogen
│   │   ├── SpecialistAgents.cs       # Domain-specific agent implementations
│   │   └── CoordinatorAgent.cs       # Master orchestration agent
│   ├── Kernel/
│   │   ├── SemanticKernelSetup.cs    # SK configuration and Ollama integration
│   │   ├── Plugins/                  # Custom SK plugins
│   │   └── Planners/                 # Custom planning strategies
│   ├── Workflows/
│   │   ├── ConversationFlows.cs      # Multi-agent conversation patterns
│   │   ├── TaskOrchestration.cs      # Complex task coordination
│   │   └── EvaluationWorkflows.cs    # Quality assessment processes
│   ├── Legacy/
│   │   └── McpBridge.cs              # Bridge for existing MCP servers
│   └── Program.cs                    # Application entry point
├── config/
│   ├── appsettings.json              # Application configuration
│   ├── agent-personas.json           # Agent personality and role definitions
│   └── ollama-config.json            # Ollama model configurations
├── tests/
│   ├── Unit/
│   ├── Integration/
│   └── Performance/
├── docs/
│   ├── migration-guide.md
│   ├── architecture.md
│   └── setup-guide.md
├── MultiAgentMsPoc.csproj
├── MultiAgentMsPoc.sln
└── README.md
```

## 💻 User Interaction & CLI Experience

Similar to your fast-agent POC's interactive CLI, this Microsoft-based solution will provide multiple interaction modes:

### **Interactive Console Session**
```bash
dotnet run                              # Start interactive multi-agent session
dotnet run --model qwen3:latest         # Use specific Ollama model
dotnet run --agent specialist           # Start with specific agent persona
```

**Console Experience:**
```
Multi-Agent Microsoft POC v1.0 🤖⚡

Type /help for commands, @agent to switch agent, /exit to quit.
Powered by: Microsoft Semantic Kernel + Ollama

** coordinator ** > Hello! I can route your request to specialist agents or handle it directly.

** user ** > Analyze the quality of my C# project and suggest improvements

** coordinator ** > I'll route this to our code analysis specialist...

[Semantic Kernel] Invoking CodeAnalystAgent with project analysis request...

** code-analyst ** > I've analyzed your C# project structure. Here are key findings:
- 15 classes found with good separation of concerns
- Suggested improvements: Add unit tests, implement dependency injection
- Architecture: Consider implementing CQRS pattern for better scalability

** user ** > @proofreader Please review this document for grammar issues

** proofreader ** > Switching to document review mode. Please provide the document...
```

### **Command-Line Workflows**
```bash
# Direct agent commands (similar to fast-agent patterns)
dotnet run -- chain "url-fetch" "social-media"           # Chain workflow
dotnet run -- parallel "proofreader,fact-checker,style"  # Parallel processing  
dotnet run -- orchestrate "complex-task.json"            # Multi-agent orchestration
dotnet run -- evaluate "content.txt" --iterations 3      # Iterative improvement
```

### **Configuration & Model Management**
```bash
dotnet run -- configure                 # Interactive configuration setup
dotnet run -- models list               # Show available Ollama models
dotnet run -- models pull qwen3:latest  # Download new Ollama model
dotnet run -- agents list               # Show available agent personas
```

### **Development & Debugging**
```bash
dotnet run -- debug                     # Enhanced logging and step-through
dotnet run -- benchmark fast-agent      # Performance comparison with original POC
dotnet run -- migrate validate          # Validate migration from fast-agent patterns
```

### **Key CLI Features**
- **Agent Switching**: Use `@agent-name` to switch between specialist agents
- **Command History**: Arrow keys for command history (like fast-agent)
- **Multi-line Input**: Toggle with Ctrl+T for complex prompts
- **Real-time Feedback**: See agent reasoning and tool usage in real-time
- **Workflow Visualization**: ASCII diagrams of multi-agent collaboration
- **Performance Metrics**: Built-in timing and token usage statistics

### **Human-in-the-Loop Integration**
```bash
** workflow-orchestrator ** > I need human input for this decision:
                             Option A: Conservative approach (safer)
                             Option B: Aggressive optimization (faster)
                             
** user ** > Option A

** workflow-orchestrator ** > Proceeding with conservative approach...
```

This maintains the familiar CLI experience from your fast-agent POC while adding the power of Microsoft's multi-agent orchestration capabilities.

---

*This migration represents a strategic evolution from proof-of-concept to enterprise-ready multi-agent AI system, leveraging the power and ecosystem of Microsoft's AI technologies.*