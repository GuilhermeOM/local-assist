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

## Integration tests: initial proposal

The goal is to verify the application's real interaction with its dependencies, for example speech synthesis through Piper. The structure below is a proposal to evolve as the first tests are implemented; there is no suite or selection mechanism configured yet.

1. Organize scenarios by integration, for example `Local.Assist.IntegrationTest/Piper/`, with names describing the operation and expected result.
2. Document each group's prerequisites and allow it to run separately from unit tests. Use explicit selection, such as xUnit categories, when the first tests are added; document the actual command with the implementation.
3. Run the real dependency and verify an observable result. For Piper, one option is to synthesize a short text and verify that the WAV is valid and contains audio, without comparing exact bytes that may vary across versions or voices.
4. Isolate temporary files per test and remove them afterward, including on failure. Avoid requiring physical audio output when testing synthesis alone.
5. Make failures and missing prerequisites clear in the results: do not present tests that did not run as validated integrations. Document external dependencies, expected duration, and any network or device effects.

Today `SpeechService.SpeechAsync` both synthesizes and plays audio, removes the WAV afterward, and uses fixed local paths for Piper and the voice. Testing synthesis alone through the application will require evaluating a way to expose or separate that step; this structure has not yet been implemented. Real playback tests will also need a configured audio environment.

## Manual end-to-end test

With the prerequisites in [development.md](development.md), start the application and ask a short question in Portuguese. After approximately two seconds of silence, check the transcript in the console and the spoken response. Also test a request that may use tools, external service unavailability, and shutdown with Ctrl+C. LLM responses vary; record the observed behavior.

When validating on Raspberry Pi, record the device, runtime and model versions, memory and CPU usage, latency per stage, and audio conditions.
