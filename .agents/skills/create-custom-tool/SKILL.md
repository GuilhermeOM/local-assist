---
name: create-custom-tool
description: Create or extend a Local.Assist Ollama custom tool, its handler, registration, and tests using the project's conventions.
---

# Create a custom tool

Inspect `docs/architecture.md`, `docs/development.md`, `Application/CustomTools/Tools.cs`, and a similar existing tool before making changes. Follow the existing layer boundaries and use the English documentation standard.

## Structure and contracts

Place each operation in `src/Local.Assist.Application/CustomTools/<Area>/<Operation>/`, with a matching namespace and two files:

- `<Operation>CustomTool.cs`: a `public sealed record <Operation>CustomTool(...) : ICustomTool` holding the tool's inputs.
- `<Operation>CustomToolHandler.cs`: an `internal sealed class <Operation>CustomToolHandler : ICustomToolHandler<<Operation>CustomTool>`. Implement `Task<PromptResult> HandleAsync(<Operation>CustomTool tool, CancellationToken cancellationToken = default)` and forward the token to asynchronous dependencies.

Keep other new concrete classes sealed unless inheritance is required. Inject dependencies through the constructor using existing abstractions; place new external integration contracts and models in Domain and implementations in Infrastructure as needed.

## Handler design

Keep handlers clean and focused on one operation, with low cyclomatic complexity. Use straightforward control flow and guard clauses; delegate substantive domain or integration logic to appropriate collaborators instead of deeply nested branches. Avoid unnecessary abstractions and allocations. Map expected dependency failures to `PromptResult.Failure` and successful results to `PromptResult.Success`, following existing patterns. Make returned messages meaningful to the model; serialize structured results when appropriate.

## Expose and register

1. Add a public static method to `Application/CustomTools/Tools.cs`, annotated with `[OllamaTool]`, returning the custom tool record. Provide XML summary and parameter descriptions that clearly tell the model when and how to use it; validate or convert inputs as appropriate.
2. Add the corresponding OllamaSharp-generated `<Operation>Tool` instance to the list passed to `Chat.SendAsync` in `Infrastructure/Services/MessageService.cs`.
3. Verify the handler is discovered by the Application assembly scan and keyed registration. The key is the custom tool type's name, not the generated tool name. Register any new dependencies using the existing DI conventions; do not duplicate the automatic handler registration.

## Validate

Use `$csharp-xunit` and `docs/testing.md` to create readable unit tests covering relevant handler success, failure, and boundary cases, and input conversion where applicable. Verify handler resolution and tool exposure when relevant. Run the appropriate tests and build, and report results or blockers; a successful build alone does not prove that an LLM invoked the tool.
