using Local.Assist.Domain.Services;
using Local.Assist.Infrastructure.Backgrounds;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NAudio.Wave;

namespace Local.Assist.UnitTest.Backgrounds;

public sealed class MicrophoneCapturerBackgroundTests
{
    [Fact]
    public void OnMicrophoneDataAvailable_WhenPlaybackEnds_ResetsAndProcessesNextBuffer()
    {
        // Arrange
        var transcription = new Mock<ITranscriptionService>();
        var speech = new Mock<ISpeechService>();

        using var playback = new SemaphoreSlim(0, 1);

        speech.SetupGet(x => x.SpeechInProgress).Returns(playback);

        var background = new MicrophoneCapturerBackground(
            NullLogger<MicrophoneCapturerBackground>.Instance,
            Mock.Of<IMessageService>(), speech.Object, transcription.Object);

        var buffer = new byte[] { 0, 0 };
        var audio = new WaveInEventArgs(buffer, buffer.Length);

        // Act
        background.OnMicrophoneDataAvailable(null, audio);
        playback.Release();
        background.OnMicrophoneDataAvailable(null, audio);

        // Assert
        transcription.Verify(x => x.StartRecording(), Times.Once);
        transcription.Verify(x => x.AddAudio(buffer, buffer.Length), Times.Once);
        transcription.Verify(x => x.HasSpeech(buffer, buffer.Length), Times.Once);
    }
}
