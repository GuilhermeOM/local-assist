# Codex instructions

## Project

Local.Assist is a local voice assistant for Linux, built with .NET 10. It uses Whisper.net for transcription, OllamaSharp for the LLM, and Piper for speech synthesis. Raspberry Pi is a future target: consider memory, CPU, storage, and latency in every solution.

Before implementing, inspect the relevant code and [docs/architecture.md](docs/architecture.md). For setup and operation, read [docs/development.md](docs/development.md); for testing, read [docs/testing.md](docs/testing.md). Update documentation when behavior or commands change. Write project documentation, including agent instructions and skills, in English.

## Organization and implementation

- Preserve existing responsibilities and references: Domain contains contracts and models; Application contains tools and handlers; Infrastructure contains implementations and integrations; the host composes services.
- Follow `.editorconfig` and existing patterns. Handle external failures with `Result` and `PromptResult` as appropriate and propagate cancellation when the contract permits.
- When a method or constructor call spans multiple lines, place the first argument on a new line after the opening parenthesis.
- Separate a declaration containing a multiline method or constructor call from adjacent declarations with blank lines. Group consecutive `using var` declarations together, and separate the group from adjacent non-using declarations with blank lines.
- Separate declaration blocks from subsequent method calls with a blank line. Surround complete multiline statements, including fluent call chains, with blank lines when adjacent to other statements.
- When adding or extending custom tools, use the `$create-custom-tool` skill. For tools and HTTP clients, follow the registrations and conventions in `docs/development.md` and verify the complete dependency injection flow.
- Avoid unnecessary dependencies, allocations, processes, and continuous work. Do not claim Raspberry Pi compatibility or performance without validation on the device.

## Tests and validation

- Tests are essential: for behavior changes, implement relevant, readable tests organized by scenario, including applicable failures and boundaries.
- When creating or changing unit tests, use the `$csharp-xunit` skill. Use xUnit, Moq for mocks, and FluentAssertions for assertions; do not add libraries for functions already covered by Moq or FluentAssertions.
- Unit tests must be independent and deterministic; integration tests must exercise real dependencies and state their prerequisites. The integration structure is evolving; follow `docs/testing.md`.
- Run checks appropriate to the change. Common commands from the repository root: `dotnet build Local.Assist.slnx`, `dotnet test tests/Local.Assist.UnitTest/Local.Assist.UnitTest.csproj`, and `dotnet test tests/Local.Assist.IntegrationTest/Local.Assist.IntegrationTest.csproj`. For the entire solution, use `dotnet test Local.Assist.slnx`.
- Report tests run, results, and blockers; discovering no tests does not validate behavior. Do not assume a build validates audio or external services.
