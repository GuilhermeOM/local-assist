# Local.Assist

Local.Assist is a local voice assistant for Linux, built with .NET. It captures speech, transcribes audio with Whisper.net, processes messages with a local LLM through OllamaSharp, and responds using Piper. The LLM can also call tools to obtain information from external services.

This personal project aims to run on a Raspberry Pi with Linux and the required dependencies, prioritizing low resource consumption.

## Getting started

You need the .NET 10 SDK, Linux with microphone and audio configured through ALSA/Pulse, Ollama at `http://localhost:11434` with the configured model, and Piper with a Portuguese voice. The code expects Piper's Python at `~/.venvs/piper/bin/python`, the `pt_BR-faber-medium` voice in `~/piper-voices`, and the `aplay` command to be available.

At first startup, if the configured Whisper model is absent from the working directory, the application attempts to download it. Geocoding and weather tools also depend on external services.

```bash
dotnet restore Local.Assist.slnx
dotnet build Local.Assist.slnx --no-restore
dotnet run --project src/Local.Assist/Local.Assist.csproj
```

The host starts microphone capture automatically; stop it with Ctrl+C. See [development and operation](docs/development.md) for configuration, models, and observability.

## Tests

```bash
dotnet test Local.Assist.slnx
```

Unit and integration test projects are in `tests/`. See [testing and validation](docs/testing.md) for conventions, commands to run projects separately, and the initial proposal for testing real integrations.

## Documentation

- [Architecture and flow](docs/architecture.md)
- [Development and operation](docs/development.md)
- [Testing and validation](docs/testing.md)
- [Documentation index](docs/README.md)

[AGENTS.md](AGENTS.md) contains instructions for agents working in this repository.
