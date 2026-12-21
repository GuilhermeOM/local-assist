using FluentAssertions;
using Local.Assist.Application;
using Local.Assist.Application.Abstractions.Behaviors;
using Local.Assist.Domain.Services;
using Local.Assist.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using OllamaSharp;

namespace Local.Assist.IntegrationTest.Ollama;

public sealed class MessageServiceTests
{
    [IntegrationFact]
    [Trait("Integration", "Ollama")]
    public async Task ProcessAsync_WhenOllamaIsUnavailable_DoesNotSpeak()
    {
        var services = new ServiceCollection();
        services.AddApplication();

        await using var provider = services.BuildServiceProvider();

        var speech = new CapturingSpeechService();
        var client = new OllamaApiClient("http://127.0.0.1:1", "unavailable");

        var service = new MessageService(
            NullLogger<MessageService>.Instance,
            speech,
            client,
            provider.GetRequiredService<CustomToolInvoker>());

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));

        var act = () => service.ProcessAsync("Olá", timeout.Token);

        await act.Should().ThrowAsync<HttpRequestException>();
        speech.Text.Should().BeNull();
    }

    [IntegrationFact]
    [Trait("Integration", "Ollama")]
    public async Task ProcessAsync_WhenOllamaResponds_SendsResponseToSpeech()
    {
        var address = Environment.GetEnvironmentVariable("OLLAMA_URL");
        var model = Environment.GetEnvironmentVariable("OLLAMA_MODEL");

        address.Should().NotBeNullOrWhiteSpace("OLLAMA_URL must identify the test server");
        model.Should().NotBeNullOrWhiteSpace("OLLAMA_MODEL must identify an installed model");

        var services = new ServiceCollection();
        services.AddApplication();

        await using var provider = services.BuildServiceProvider();

        var speech = new CapturingSpeechService();
        var client = new OllamaApiClient(address!, model!);

        var service = new MessageService(
            NullLogger<MessageService>.Instance,
            speech,
            client,
            provider.GetRequiredService<CustomToolInvoker>());

        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));

        await service.ProcessAsync("Diga olá brevemente.", timeout.Token);

        speech.Text.Should().NotBeNullOrWhiteSpace();
    }

    private sealed class CapturingSpeechService : ISpeechService
    {
        public SemaphoreSlim SpeechInProgress { get; } = new(1, 1);
        public string? Text { get; private set; }

        public Task SpeechAsync(string text, CancellationToken cancellationToken = default)
        {
            Text = text;
            return Task.CompletedTask;
        }
    }
}
