# Architecture and project context

## Purpose

Local.Assist is a personal local voice assistant for Linux. It captures speech, transcribes audio, queries an LLM through OllamaSharp, and synthesizes the response in Brazilian Portuguese. Tools allow the model to request data from external integrations. The intention is also to run it on a Raspberry Pi configured with Linux and the necessary tools, with attention to memory, CPU, latency, storage, and power consumption.

## Structure

| Path | Current responsibility |
| --- | --- |
| `src/Local.Assist/` | .NET Worker host, service composition, configuration, and logging. |
| `src/Local.Assist.Domain/` | Service and client contracts, response models, audio constants, errors, `Result`, and `PromptResult`. |
| `src/Local.Assist.Application/` | LLM tools, handlers, invocation, and dependency injection registration. |
| `src/Local.Assist.Infrastructure/` | Audio capture and processing, Ollama, HTTP clients, resilience, and service implementations. |
| `tests/` | Separate unit and integration test projects. |
| `docker-compose.yaml`, `loki-config.yaml` | Supporting Loki and Grafana services; they do not start the application or Ollama. |
| `tests/Local.Assist.IntegrationTest/` | Separate Compose environment for real Piper, Whisper, and Ollama integration tests. |

Project references: Application → Domain; Infrastructure → Application and Domain; host → all three. The solution is `Local.Assist.slnx`. The code uses .NET 10; see the `.csproj` files for dependency versions.

## Execution flow

1. `Program.cs` creates the host, configures Serilog, and registers Application and Infrastructure. At startup, Infrastructure checks for the Whisper model and may download it.
2. `MicrophoneCapturerBackground` uses `AlsaIn("pulse")` to capture mono PCM at 16 kHz and 16 bits. `TranscriptionService` accumulates samples and detects activity using RMS (`RCMThreshold = 0.01`). After two seconds of silence, Whisper transcribes in Portuguese.
3. `MessageService` sends the transcription in a JSON prompt to an OllamaSharp `Chat`, with instructions for brief responses in Portuguese. The singleton service retains the chat. The response is accumulated before synthesis.
4. The model can call date/time, coordinate, and weather tools. `CustomToolInvoker` uses the default invoker, creates a scope, and resolves the handler associated with the tool type. The `PromptResult` is serialized for the LLM.
5. `SpeechService` invokes Piper in an external process, creates a temporary WAV, and plays it with `aplay`. A semaphore prevents capture of playback audio during playback; the file is deleted afterward.

Fully offline operation is not guaranteed: Nominatim and Open-Meteo are external services, and the initial Whisper model download requires network access. Ollama also needs the model to be locally available.

## Integrations and tools

Definitions in `Application/CustomTools/Tools.cs` use `[OllamaTool]` and return records implementing `ICustomTool`. Each handler implements `ICustomToolHandler<T>` and returns `PromptResult`. Scrutor discovers handlers in the Application assembly; keyed registration uses the tool type name. Tools available to the chat are explicitly listed in `Infrastructure/Services/MessageService.cs`.

HTTP contracts and models live in Domain, and implementations in Infrastructure. Clients return `Result<T>`; handlers translate failures into `PromptResult.Failure`.

HTTP clients are configured by name, matching the implementation class name. Polly applies exponential backoff retry and a circuit breaker to network and timeout exceptions specified in `ResilienceBuilder`; HTTP error responses alone are not handled by these policies. Clients convert exceptions, including cancellations, into failure results: consider this when changing cancellation propagation.
