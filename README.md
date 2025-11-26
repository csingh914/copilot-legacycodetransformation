# Modernizing Legacy .NET Applications with GitHub Copilot

## Exercise Overview
**Scenario:** You have inherited a legacy "E-Commerce Catalog Service" written in ASP.NET Web API 2 on .NET Framework 4.7.2. Your goal is to modernize this application to .NET 8, adopting modern practices like Dependency Injection, Entity Framework Core, and Async/Await.

**Difficulty:** Intermediate
**Estimated Time:** 2-3 Hours
**Prerequisites:**
- Visual Studio 2022 or VS Code
- .NET 8 SDK installed
- GitHub Copilot extension installed and active
- Basic knowledge of C# and REST APIs

## Initial Setup

### 1. The Legacy Project
Imagine a solution structure like this (or clone the provided repo):
- **CatalogService.Api** (ASP.NET Web API 2, .NET 4.7.2)
  - `Controllers/ProductsController.cs` (Synchronous, direct SQL access or legacy repository)
  - `Models/Product.cs`
  - `App_Start/WebApiConfig.cs`
  - `Web.config` (Contains connection strings and app settings)
  - `Global.asax.cs`
- **CatalogService.Tests** (MSTest V1)
  - `Controllers/ProductsControllerTests.cs`

### 2. Key Legacy Patterns to Identify
- **ADO.NET:** Usage of `SqlConnection`, `SqlCommand`, and `SqlDataReader` directly in controllers or repositories.
- **Synchronous Code:** Methods returning `IHttpActionResult` without `async/await`.
- **Legacy DI:** Usage of `Unity` or `Autofac` configured in `Global.asax` or `WebApiConfig`, or no DI at all (static access).
- **Configuration:** `ConfigurationManager.AppSettings["Key"]`.

---

## Phase-by-Phase Instructions

### Phase 1: Assessment & Planning
**Goal:** Understand the scope of work and identify blockers.

1.  **Analyze the Solution:** Open the solution in VS Code/Visual Studio.
2.  **Use Copilot Chat:**
    *   Open the Chat panel.
    *   **Prompt:** `@workspace /explain Describe the architecture of this legacy Web API project. What are the main dependencies and data access patterns used?`
    *   **Prompt:** `What are the major breaking changes I should expect when migrating this .NET Framework 4.7.2 Web API to .NET 8?`
3.  **Create a Plan:**
    *   **Prompt:** `Create a step-by-step checklist for migrating this ASP.NET Web API 2 project to ASP.NET Core 8.`

### Phase 2: Project File Modernization
**Goal:** Convert the project structure to the modern SDK style.

1.  **Upgrade .csproj:**
    *   Create a new .NET 8 Web API project next to the legacy one (reference) OR use the `.upgrade-assistant` tool if available.
    *   For this exercise, we will manually update the `.csproj`.
    *   **Prompt:** `Show me the content of a minimal .NET 8 Web API .csproj file. How does it differ from the old XML format?`
2.  **Update NuGet Packages:**
    *   **Prompt:** `I am migrating to .NET 8. What is the modern equivalent of the 'System.Data.SqlClient' package?` (Hint: `Microsoft.Data.SqlClient`)
    *   **Prompt:** `Do I still need 'Microsoft.AspNet.WebApi.Core' in .NET 8?`

### Phase 3: Dependency Management & Configuration
**Goal:** Replace `Web.config` and legacy DI.

1.  **Migrate Configuration:**
    *   Create `appsettings.json`.
    *   **Prompt:** `Convert this XML connection string from Web.config to a JSON format for appsettings.json.`
    *   **Prompt:** `How do I read configuration values in .NET 8 Program.cs using IConfiguration?`
2.  **Setup Dependency Injection:**
    *   In `Program.cs` (replacing `Global.asax`), set up the container.
    *   **Prompt:** `How do I register a scoped service 'IProductRepository' in .NET 8 Program.cs?`

### Phase 4: Code Modernization
**Goal:** Refactor the code to use modern patterns.

1.  **Convert to Async/Await:**
    *   Open `ProductRepository.cs`.
    *   Highlight a synchronous method (e.g., `GetById`).
    *   **Copilot Inline:** Start typing `public async Task<Product>...` and let Copilot autocomplete the async implementation.
    *   **Prompt:** `/fix Convert this synchronous ADO.NET method to use async/await patterns properly.`
2.  **Modernize Data Access (Optional - Move to EF Core):**
    *   **Prompt:** `Generate an Entity Framework Core DbContext and Product entity based on this SQL table schema: [Paste Schema or ADO.NET code].`
    *   **Prompt:** `Rewrite this raw SQL query using EF Core LINQ.`
3.  **Update Controllers:**
    *   Change `ApiController` to `ControllerBase`.
    *   **Prompt:** `Refactor this legacy ApiController to a .NET 8 API Controller using constructor injection.`

### Phase 5: Unit Test Migration
**Goal:** Ensure tests pass in the new framework.

1.  **Migrate Test Project:**
    *   Update the test project to .NET 8.
    *   Replace `MSTest.TestAdapter` with `Microsoft.NET.Test.Sdk` and `xUnit` (or keep MSTest V2).
2.  **Fix Assertions:**
    *   **Prompt:** `Convert these MSTest assertions to xUnit assertions.` (e.g., `Assert.AreEqual` -> `Assert.Equal`)
3.  **Update Mocks:**
    *   If using an old mocking framework, migrate to `Moq` or `NSubstitute`.
    *   **Prompt:** `How do I mock 'IProductRepository' using Moq in xUnit?`

### Phase 6: Verification & Optimization
**Goal:** Polish the application.

1.  **Fix Compilation Errors:**
    *   Use Copilot to explain obscure errors.
    *   **Prompt:** `@terminal /explain What does this compilation error mean and how do I fix it?`
2.  **Performance Check:**
    *   **Prompt:** `Review this method for performance bottlenecks and suggest improvements using .NET 8 features.`
3.  **Code Quality:**
    *   **Prompt:** `Refactor this code to use C# 12 features like primary constructors and collection expressions.`

---

## Copilot Usage Guide Summary

| Task | Prompt Example |
|------|----------------|
| **Analysis** | `@workspace /explain How does the current authentication mechanism work?` |
| **Migration** | `Convert this Web.config appSettings section to appsettings.json format.` |
| **Refactoring** | `Refactor this method to use the Repository pattern and Dependency Injection.` |
| **Testing** | `Generate xUnit tests for the ProductsController Create method covering success and failure scenarios.` |
| **Debugging** | `/fix Fix the null reference warning in this code block.` |

## Deliverables
1.  **Modernized Solution:** A compiling .NET 8 Web API.
2.  **Test Suite:** Passing unit tests using a modern framework.
3.  **Migration Report:** A short markdown file listing the major changes made (generated with Copilot's help!).

## Troubleshooting
- **Issue:** `System.Configuration.ConfigurationManager` is missing.
    - **Fix:** Install `System.Configuration.ConfigurationManager` NuGet package or migrate to `IConfiguration`.
- **Issue:** `Thread.CurrentPrincipal` is null.
    - **Fix:** .NET Core handles identity differently. Use `IHttpContextAccessor`.

## Resources
- [Migrate from ASP.NET to ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/migration/proper-to-2x/)
- [Overview of porting from .NET Framework to .NET](https://learn.microsoft.com/en-us/dotnet/core/porting/)
