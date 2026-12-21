# Development and local operation

## Setup

- Install the .NET 10 SDK and restore packages with `dotnet restore Local.Assist.slnx`.
- Make Ollama available at `http://localhost:11434` with the model specified by `LLModel`. The address is hard-coded in `Infrastructure/DependencyInjection.cs`; check that the model supports tool calls.
- Use Linux with ALSA capture through the `pulse` device, a working microphone, and audio output. The code runs `aplay -D pulse`.
- Make Piper available in the Python environment at `~/.venvs/piper/bin/python` and the `pt_BR-faber-medium` voice in `~/piper-voices`, the paths used by `SpeechService`. These external dependencies are not installed by the project.
- Configure `STTModel` with a value recognized by `Whisper.net.Ggml.GgmlType`. The default is `small`: if `ggml-small.bin` is missing from the working directory, the code attempts to download it at startup. Ensure space, write permission, and network access for the initial download.

Defaults are in `src/Local.Assist/appsettings.json`; the launch profile uses `DOTNET_ENVIRONMENT=Development` and also loads `appsettings.Development.json`. Both currently define `STTModel`, `LLModel`, HTTP clients, logging, and `Devices`. Development values can override defaults. Use host configuration providers, such as environment variables (`LLModel`, `STTModel`, or `HttpClients__0__BaseAddress`), for local adjustments.

From the repository root:

```bash
dotnet restore Local.Assist.slnx
dotnet build Local.Assist.slnx --no-restore
dotnet run --project src/Local.Assist/Local.Assist.csproj
```

The host starts capture automatically; stop it with Ctrl+C. The Whisper model path is relative to the process working directory, so check where the command was started when looking for the file.

For auxiliary observability, `docker compose up -d` starts Loki on port 3100 and Grafana on port 3000. Serilog is configured for console and Loki. Compose enables anonymous administrative access to Grafana, and Loki has no authentication: keep this configuration in a controlled environment. These services are optional for development, but the Loki sink is configured by default; check logs if it is unavailable.

For the separate Docker environment that runs integration tests with Piper, Whisper, and Ollama, see [testing.md](testing.md). It does not start the application host or access audio devices.

## Change conventions

- Inspect related code before changing behavior and preserve the layer references described in [architecture.md](architecture.md). Follow `.editorconfig`, namespaces, and existing patterns in the affected area.
- Shared contracts and models belong in Domain; tool orchestration and handlers in Application; external service and device details in Infrastructure; composition in the host and `DependencyInjection` extensions.
- Prefer asynchronous operations and propagate `CancellationToken` when the contract permits. Handle external failures explicitly using the existing `Result` and `PromptResult` types.
- For a tool, create an `ICustomTool` record and an `ICustomToolHandler<T>` handler in `Application/CustomTools/<area>/<operation>/`; expose a documented `[OllamaTool]` method in `Tools.cs` and include the generated tool in the `MessageService` list. Verify DI resolution and the result format sent to the model.
- For an HTTP client, create contracts/models in Domain and an implementation in Infrastructure; register it with `AddCustomHttpClient` and add configuration in `HttpClients` with `Name` equal to the implementation class name. Review timeout, failure behavior, and retry safety for the operation.
- Avoid unjustified dependencies and processes, unbounded buffers, and repeated work in audio paths. Measure memory, CPU, and latency on target hardware before claiming a change is suitable for Raspberry Pi.
- Do not commit secrets, personal audio, or transcripts. Transcripts, thoughts, and addresses can be logged; consider privacy when changing logging and integrations.

## Guidance for AI agents

Read [architecture.md](architecture.md) and [testing.md](testing.md) before implementing changes; verify details in the referenced code, as documentation can become outdated. Distinguish implemented behavior from future goals, stay within the task scope, and update these documents when contracts, flows, or commands change. Do not assume a build validates audio, models, or external services.
