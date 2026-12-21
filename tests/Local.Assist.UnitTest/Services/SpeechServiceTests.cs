using FluentAssertions;
using Local.Assist.Infrastructure.Services;

namespace Local.Assist.UnitTest.Services;

public sealed class SpeechServiceTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public async Task SpeechAsync_WhenTextIsBlank_CompletesWithoutStartingPiper(string text)
    {
        // Arrange
        var service = new SpeechService();

        // Act
        var act = () => service.SpeechAsync(text);

        // Assert
        await act.Should().NotThrowAsync();
        service.SpeechInProgress.CurrentCount.Should().Be(1);
    }
}
