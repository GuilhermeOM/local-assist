using FluentAssertions;
using Local.Assist.Domain.Constants;
using Local.Assist.Infrastructure.Services;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Local.Assist.IntegrationTest.Voice;

public sealed class VoicePipelineTests
{
    [IntegrationFact]
    [Trait("Integration", "Voice")]
    public async Task Whisper_WhenNoAudioIsRecorded_ReturnsEmptyTranscript()
    {
        var modelPath = Environment.GetEnvironmentVariable("WHISPER_MODEL_PATH");

        modelPath.Should().NotBeNullOrWhiteSpace("WHISPER_MODEL_PATH must point to a Whisper model");
        File.Exists(modelPath).Should().BeTrue("the configured Whisper model must exist");

        using var transcription = new TranscriptionService(modelPath!);

        transcription.StartRecording();

        var transcript = await transcription.StopAndTranscribeAsync();

        transcript.Should().BeEmpty();
    }

    [IntegrationFact]
    [Trait("Integration", "Voice")]
    public async Task PiperAndWhisper_WhenSpeechIsSynthesized_TranscribesTheAudio()
    {
        var modelPath = Environment.GetEnvironmentVariable("WHISPER_MODEL_PATH");

        modelPath.Should().NotBeNullOrWhiteSpace("WHISPER_MODEL_PATH must point to a Whisper model");
        File.Exists(modelPath).Should().BeTrue("the configured Whisper model must exist");

        var wavFile = Path.Combine(Path.GetTempPath(), $"local-assist-{Guid.NewGuid():N}.wav");

        try
        {
            var speech = new SpeechService();

            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));

            await speech.CreateAudioAsync("Olá assistente, este é um teste de voz.", wavFile, timeout.Token);

            using var reader = new WaveFileReader(wavFile);

            reader.WaveFormat.Channels.Should().Be(1);
            reader.Length.Should().BeGreaterThan(0);

            var resampler = new WdlResamplingSampleProvider(reader.ToSampleProvider(), AudioConstants.SampleRate);
            var pcm = new SampleToWaveProvider16(resampler);

            using var transcription = new TranscriptionService(modelPath!);

            var buffer = new byte[AudioConstants.SampleRate / 5 * 2];
            var hasSpeech = false;

            int read;

            transcription.StartRecording();

            while ((read = pcm.Read(buffer)) > 0)
            {
                hasSpeech |= transcription.HasSpeech(buffer, read);
                transcription.AddAudio(buffer, read);
            }

            var transcript = await transcription.StopAndTranscribeAsync();

            hasSpeech.Should().BeTrue("the synthesized WAV should contain audible speech");
            transcript.Should().ContainEquivalentOf("assistente");
            transcript.Should().ContainEquivalentOf("teste");
        }
        finally
        {
            File.Delete(wavFile);
        }
    }
}
