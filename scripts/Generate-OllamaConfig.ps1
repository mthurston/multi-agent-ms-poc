# TODO: ollama to dictate more model information and capabilities.  consider these within config/agent management

param(
    [string]$BaseUrl = "http://localhost:11434"
)

Write-Host "Generating Enhanced Ollama Configuration..." -ForegroundColor Cyan

# Detect system performance for token optimization
try {
    $systemInfo = Get-ComputerInfo -Property TotalPhysicalMemory -ErrorAction SilentlyContinue
    $totalMemoryGB = [math]::Round($systemInfo.TotalPhysicalMemory / 1GB, 1)
    if ($totalMemoryGB -eq 0 -or $null -eq $totalMemoryGB) {
        throw "TotalPhysicalMemory is 0 or null"
    }
}
catch {
    # Fallback method using WMI
    try {
        $memory = Get-WmiObject -Class Win32_ComputerSystem
        $totalMemoryGB = [math]::Round($memory.TotalPhysicalMemory / 1GB, 1)
        if ($totalMemoryGB -eq 0 -or $null -eq $totalMemoryGB) {
            throw "WMI TotalPhysicalMemory is 0 or null"
        }
    }
    catch {
        # Final fallback using CIM
        try {
            $memory = Get-CimInstance -ClassName Win32_ComputerSystem
            $totalMemoryGB = [math]::Round($memory.TotalPhysicalMemory / 1GB, 1)
            if ($totalMemoryGB -eq 0 -or $null -eq $totalMemoryGB) {
                throw "CIM TotalPhysicalMemory is 0 or null"
            }
        }
        catch {
            Write-Warning "Could not detect system memory, using default value"
            $totalMemoryGB = 16.0  # Default assumption
        }
    }
}

$cpuCores = $env:NUMBER_OF_PROCESSORS

# Determine performance tier and token multiplier
$performanceTier = "medium"
$tokenMultiplier = 1.0

if ($totalMemoryGB -ge 32 -and $cpuCores -ge 16) {
    $performanceTier = "high"
    $tokenMultiplier = 1.5
}
elseif ($totalMemoryGB -ge 16 -and $cpuCores -ge 8) {
    $performanceTier = "medium"
    $tokenMultiplier = 1.0
}
else {
    $performanceTier = "low"
    $tokenMultiplier = 0.7
}

Write-Host "System Performance: $performanceTier tier ($totalMemoryGB GB RAM, $cpuCores cores)" -ForegroundColor Yellow
Write-Host "Token Multiplier: $tokenMultiplier" -ForegroundColor Yellow
Write-Host ""

# Define parameter profiles based on model capabilities
# These profiles are optimized for different types of AI tasks:
#
# Temperature: Controls randomness in responses
#   - Low (0.2-0.3): More deterministic, focused responses for precise tasks
#   - Medium (0.6-0.7): Balanced creativity and consistency for general use
#   - High (0.9): More creative and varied responses for brainstorming
#
# MaxTokens: Maximum response length, adjusted based on system performance
#   - Thinking models need more tokens for reasoning chains and explanations
#   - Code models need sufficient tokens for complete functions and documentation
#   - Conversation models use fewer tokens for quick, natural responses
#
# TopP (nucleus sampling): Controls diversity by limiting token selection
#   - Lower values (0.8): More focused, coherent responses
#   - Higher values (0.9-0.95): More diverse vocabulary and creative expression
#
$parameterProfiles = @{
    "thinking"     = @{
        temperature = 0.3
        maxTokens   = 8192
        topP        = 0.8
        description = "Optimized for reasoning and analytical tasks"
    }
    "general"      = @{
        temperature = 0.7
        maxTokens   = 4096
        topP        = 0.9
        description = "Balanced settings for general purpose use"
    }
    "code"         = @{
        temperature = 0.2
        maxTokens   = 6144
        topP        = 0.85
        description = "Precise settings for code generation and debugging"
    }
    "creative"     = @{
        temperature = 0.9
        maxTokens   = 4096
        topP        = 0.95
        description = "High creativity for writing and brainstorming"
    }
    "conversation" = @{
        temperature = 0.6
        maxTokens   = 3072
        topP        = 0.9
        description = "Natural conversational responses"
    }
}

# Adjust maxTokens based on performance tier
foreach ($profile in $parameterProfiles.Keys) {
    $paramProfile = $parameterProfiles[$profile]
    $paramProfile.maxTokens = [math]::Floor($paramProfile.maxTokens * $tokenMultiplier)
}

# Function to get model capabilities from ollama API
function Get-ModelCapabilities {
    param([string]$modelName, [string]$baseUrl = "http://localhost:11434")
    
    try {
        $showUrl = "$baseUrl/api/show"
        $body = @{ name = $modelName } | ConvertTo-Json
        
        $response = Invoke-RestMethod -Uri $showUrl -Method Post -Body $body -ContentType "application/json" -TimeoutSec 30
        
        # Extract capabilities from the response
        $capabilities = @()
        if ($response.details -and $response.details.capabilities) {
            $capabilities = $response.details.capabilities
        }
        elseif ($response.capabilities) {
            $capabilities = $response.capabilities
        }
        
        # If no capabilities found, try to infer from model info
        if ($capabilities.Count -eq 0) {
            $capabilities = @("completion")  # Default capability
            
            # Try to infer from model name or other properties
            if ($modelName -match "code|coder|codestral") {
                $capabilities += "code"
            }
            if ($modelName -match "r1|reasoning|qwq") {
                $capabilities += "thinking"
            }
            if ($modelName -match "instruct|chat") {
                $capabilities += "chat"
            }
        }
        
        return $capabilities
    }
    catch {
        Write-Warning "Could not get capabilities for $modelName from API: $($_.Exception.Message)"
        
        # Fallback inference from model name
        $capabilities = @("completion")
        if ($modelName -match "code|coder|codestral") {
            $capabilities += "code"
        }
        if ($modelName -match "r1|reasoning|qwq") {
            $capabilities += "thinking"
        }
        if ($modelName -match "instruct|chat") {
            $capabilities += "chat"
        }
        
        return $capabilities
    }
}

# Function to determine category from capabilities
function Get-CategoryFromCapabilities {
    param([string[]]$capabilities)
    
    if ($capabilities -contains "thinking") {
        return "thinking"
    }
    elseif ($capabilities -contains "code" -or $capabilities -contains "coding") {
        return "code"
    }
    elseif ($capabilities -contains "creative" -or $capabilities -contains "creativity") {
        return "creative"
    }
    elseif ($capabilities -contains "chat" -or $capabilities -contains "conversation") {
        return "conversation"
    }
    else {
        return "general"  # Default for completion and other capabilities
    }
}

$modelsOutput = ollama list
$modelLines = $modelsOutput | Select-Object -Skip 1 | Where-Object { $_.Trim() -ne "" }
$models = @()
$isFirst = $true

foreach ($line in $modelLines) {
    if ($line -match "^(\S+)") {
        $modelName = $matches[1]
        
        # Get model capabilities from API
        Write-Host "Analyzing capabilities for: $modelName" -ForegroundColor Cyan
        $capabilities = Get-ModelCapabilities -modelName $modelName -baseUrl $BaseUrl
        $category = Get-CategoryFromCapabilities -capabilities $capabilities
        
        Write-Host "  Capabilities: $($capabilities -join ', ')" -ForegroundColor Gray
        Write-Host "  Category: $category" -ForegroundColor Gray
        
        # Get parameters from profile
        $paramProfile = $parameterProfiles[$category]
        
        # Generate display name and description
        $displayName = $modelName
        $description = "Ollama model - " + $paramProfile.description       
        
        $models += @{
            name        = $modelName
            displayName = $displayName
            description = $description
            category    = $category
            isDefault   = $isFirst
            parameters  = @{
                temperature = $paramProfile.temperature
                maxTokens   = $paramProfile.maxTokens
                topP        = $paramProfile.topP
            }
        }
        $isFirst = $false
        Write-Host "Configured: $displayName [$category]" -ForegroundColor Green
    }
}

$config = @{
    models             = $models
    connectionSettings = @{ baseUrl = $BaseUrl; timeoutSeconds = 60; retryAttempts = 3; retryDelay = 1000 }
}

$config | ConvertTo-Json -Depth 10 | Out-File "config/ollama-config.json" -Encoding UTF8
Write-Host "Generated: config/ollama-config.json" -ForegroundColor Green
Write-Host ""
Write-Host "Parameter Profiles Used:" -ForegroundColor Yellow
foreach ($profile in $parameterProfiles.Keys) {
    $p = $parameterProfiles[$profile]
    Write-Host "  $profile`: temp=$($p.temperature), tokens=$($p.maxTokens), topP=$($p.topP)" -ForegroundColor Gray
}
