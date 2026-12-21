# Testing and validation

Tests are an essential part of every change: they must demonstrate expected behavior and be easy to read and maintain. When implementing a change, include relevant tests for altered behavior and run appropriate checks. Report what was run, the results, and any dependency that blocked validation.

## Current structure

- `tests/Local.Assist.UnitTest/`: unit test project with xUnit, Moq, and FluentAssertions.
- `tests/Local.Assist.IntegrationTest/`: integration test project with xUnit and FluentAssertions.

The projects are included in `Local.Assist.slnx`. Both use .NET 10 and have test execution and coverage infrastructure declared in their respective `.csproj` files. Check references to production projects and add the necessary ones when implementing tests.

Run the solution's tests or select a project explicitly:

```bash
dotnet test Local.Assist.slnx
dotnet test tests/Local.Assist.UnitTest/Local.Assist.UnitTest.csproj
dotnet test tests/Local.Assist.IntegrationTest/Local.Assist.IntegrationTest.csproj
```

`dotnet build Local.Assist.slnx` compiles the projects in the solution but does not validate integrations. A run with no tests discovered does not prove behavior: check the number of tests executed and the result.

## Unit test standards

- Use xUnit for execution, **Moq for mocks**, and **FluentAssertions for assertions**. Do not add libraries for functionality already covered by Moq or FluentAssertions. The configured runner and coverage collector remain part of the test infrastructure.
- Organize tests by project and feature, mirroring the `src` structure when it helps locate the class under test. Name the class `<ClassUnderTest>Tests` and the method to express behavior, condition, and expected result, for example `HandleAsync_WhenClientFails_ReturnsFailure`.
- Visually separate preparation, execution, and verification (Arrange, Act, Assert). Keep inputs and expectations close to the test; use helpers only when they make intent clearer.
- Each test should have a clear scenario and expectation. Prefer checking observable results and effects over internal details. Use Moq's `Verify` when the interaction is a relevant part of the behavior.
- Cover success, failure, and boundary cases relevant to the change. Use `[Theory]` for scenarios that share a rule and differ only in data, provided the test remains readable.
- Keep tests independent, deterministic, and fast. Mock external dependencies with Moq where appropriate; do not rely on real networks, microphones, LLMs, or clocks to prove a unit-level rule.

## Integration tests

The integration suite exercises real dependencies, separately from the fast unit suite. Tests have the `Integration` trait (`Voice` or `Ollama`) and require `LOCAL_ASSIST_INTEGRATION=1`. A normal `dotnet test` discovers and reports them as skipped; skips do not validate integrations. When enabled, missing models and services fail the test instead of being silently skipped.

The voice scenario invokes the application's Piper synthesis, checks the resulting WAV, converts it to the 16 kHz mono PCM used by capture, and feeds it to the real transcription service and Whisper. It checks speech detection and meaningful words in the transcript, not exact audio bytes. This is synthetic speech: it does not validate a microphone, ALSA, silence timing, playback, or acoustic conditions. The Ollama scenario uses the real application message service and tool definitions, a real Ollama server and model, and captures the text delivered to the speech contract; it checks for a nonempty response, not exact model output. It does not require external weather services or guarantee tool invocation. These are separate integration boundaries, not a complete host end-to-end test.

### Docker Compose

Install Docker Engine and Compose, and allow access to image registries, NuGet, PyPI, Hugging Face, and the Ollama model registry. From the repository root:

```bash
docker compose -f tests/Local.Assist.IntegrationTest/compose.yaml run --build --rm tests
docker compose -f tests/Local.Assist.IntegrationTest/compose.yaml down
```

The first command builds the test image, starts an isolated Ollama server, waits for its health check and model pull, and runs both tests. It returns the test container's exit code. The second stops the server; named volumes retain models for subsequent runs. To deliberately remove the downloaded test models, use `docker compose -f tests/Local.Assist.IntegrationTest/compose.yaml down --volumes`.

Piper 1.8.0 and the Faber voice, Whisper base, and `qwen2.5:0.5b` are test dependencies. They are smaller than the default application models and do not establish their quality or performance. The first run downloads the Ollama image (about 2.2 GB compressed on amd64), the SDK image, and several hundred MB of models; allow at least 10 GB of free disk space and several minutes; CPU inference can take longer on slower machines. No host audio devices or exposed ports are needed. The runner uses persistent volumes and downloads model files to temporary names, verifies their SHA-256 checksums, and moves them into place. Cached files are verified before reuse. Ollama must be reachable and its model pull must finish before tests start; failed downloads or inference fail the run. Volumes are shared by runs of this Compose project, so do not run initialization concurrently.

### Running against local dependencies

The voice test requires the Piper executable and voice paths described in [development.md](development.md). Supply an existing Whisper model. The Ollama test requires a running server and a tool-capable model already installed there:

```bash
LOCAL_ASSIST_INTEGRATION=1 WHISPER_MODEL_PATH=/absolute/path/to/ggml-small.bin \
  dotnet test tests/Local.Assist.IntegrationTest/Local.Assist.IntegrationTest.csproj --filter 'Integration=Voice'
LOCAL_ASSIST_INTEGRATION=1 OLLAMA_URL=http://localhost:11434 OLLAMA_MODEL=qwen2.5:0.5b \
  dotnet test tests/Local.Assist.IntegrationTest/Local.Assist.IntegrationTest.csproj --filter 'Integration=Ollama'
```

Tests use isolated temporary WAV files and clean them up even after a failure. Piper and Ollama requests have timeouts; the current transcription contract does not support cancellation, so its inference has no in-process timeout. Only run integration tests against test dependencies: models consume CPU and memory and a model may request configured tools. Treat test failures and skipped tests separately when reporting validation.

## Manual end-to-end test

With the prerequisites in [development.md](development.md), start the application and ask a short question in Portuguese. After approximately two seconds of silence, check the transcript in the console and the spoken response. Also test a request that may use tools, external service unavailability, and shutdown with Ctrl+C. LLM responses vary; record the observed behavior.

When validating on Raspberry Pi, record the device, runtime and model versions, memory and CPU usage, latency per stage, and audio conditions.
