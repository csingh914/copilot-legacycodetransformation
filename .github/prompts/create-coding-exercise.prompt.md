---
description: 'Generate a comprehensive coding exercise for modernizing legacy .NET projects using GitHub Copilot'

---

# Create Legacy .NET Modernization Exercise

You are tasked with creating a comprehensive coding exercise that teaches developers how to modernize a legacy .NET project using GitHub Copilot.

## Exercise Requirements

Generate a complete coding exercise package that includes:

### 1. Legacy Project Setup
- A legacy .NET Framework project (specify version: e.g., .NET Framework 4.5-4.8)
- Project type (e.g., Web API, MVC, Console App, Class Library)
- Realistic legacy code patterns including:
  - Outdated dependency injection patterns (or lack thereof)
  - Legacy data access patterns (ADO.NET, early Entity Framework)
  - Obsolete NuGet packages
  - Non-async/await patterns
  - Legacy unit testing frameworks (e.g., MSTest V1, NUnit 2.x)
  - Configuration using app.config/web.config

### 2. Target Modernization Goal
Specify the target framework: .NET 6, .NET 7, or .NET 8

### 3. Step-by-Step Exercise Instructions

Create detailed steps covering:

**Phase 1: Assessment & Planning**
- How to use Copilot Chat to analyze the legacy codebase
- Identifying breaking changes and compatibility issues
- Creating a modernization checklist

**Phase 2: Project File Modernization**
- Converting .csproj from old format to SDK-style
- Updating target framework
- Using Copilot to suggest modern package alternatives

**Phase 3: Dependency Management**
- Identifying outdated NuGet packages
- Using Copilot to find modern equivalents for deprecated packages
- Resolving breaking changes in third-party dependencies
- Handling packages with no direct migration path

**Phase 4: Code Modernization**
- Converting to async/await patterns
- Implementing modern dependency injection
- Refactoring configuration (appsettings.json, IConfiguration)
- Updating data access patterns to modern Entity Framework Core
- Applying C# language feature improvements (pattern matching, nullable reference types, etc.)

**Phase 5: Unit Test Migration**
- Migrating to modern test frameworks (xUnit, NUnit 3.x, MSTest V2)
- Updating mocking libraries (Moq, NSubstitute)
- Modernizing test patterns and assertions
- Fixing tests broken by framework changes

**Phase 6: Verification & Optimization**
- Running and fixing compilation errors
- Performance improvements using modern .NET features
- Code quality checks and refactoring opportunities

### 4. Copilot Usage Guide

For each phase, include:
- **Copilot Chat prompts** to use (e.g., "/explain this legacy pattern", "How do I modernize this code to .NET 8?")
- **Inline suggestions** scenarios where Copilot autocomplete helps
- **Code review** prompts for validation
- **Best practices** queries for modern .NET patterns

### 5. Exercise Deliverables

Include:
- Initial legacy project structure and code
- Expected final project structure
- Checkpoint solutions for each phase
- Common pitfalls and troubleshooting guide
- Assessment criteria for students

### 6. Difficulty Level & Duration
- Specify: Beginner/Intermediate/Advanced
- Estimated completion time
- Prerequisites knowledge required

## Output Format

Structure the exercise as:

1. **Exercise Overview** - Learning objectives, prerequisites, estimated time
2. **Initial Setup** - Clone instructions, legacy project description
3. **Phase-by-Phase Instructions** - Detailed steps with Copilot prompts
4. **Verification Steps** - How to confirm success at each phase
5. **Troubleshooting Guide** - Common issues and solutions
6. **Additional Challenges** (optional) - Advanced modernization tasks
7. **Resources** - Links to .NET migration guides, Copilot tips

## Example Copilot Prompts to Include

- "Analyze this .NET Framework 4.7 project and list modernization steps for .NET 8"
- "Convert this WebApiConfig.cs to .NET 8 Program.cs with minimal APIs"
- "What's the modern .NET 8 equivalent of System.Configuration.ConfigurationManager?"
- "Refactor this ADO.NET code to use Entity Framework Core"
- "Update these MSTest V1 tests to xUnit with modern patterns"

---

Now, based on the above template, please specify:
1. What type of legacy .NET project should this exercise focus on? (Web API, MVC, Desktop, etc.)
2. What legacy framework version? (.NET Framework 4.5, 4.7.2, etc.)
3. What target modern framework? (.NET 6, 7, or 8?)
4. What difficulty level? (Beginner/Intermediate/Advanced)
5. Any specific legacy patterns or technologies to emphasize? (WCF, ASMX, specific ORMs, etc.)