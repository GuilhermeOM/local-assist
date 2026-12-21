using FluentAssertions;
using Local.Assist.Application.CustomTools.Location.GetWeather;
using Local.Assist.Domain.HttpClients.OpenMeteo;
using Local.Assist.Domain.HttpClients.OpenMeteo.Responses;
using Local.Assist.Domain.Shared;
using Moq;

namespace Local.Assist.UnitTest.CustomTools;

public sealed class GetWeatherCustomToolHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenClientFails_ReturnsFailureDescription()
    {
        // Arrange
        var client = new Mock<IOpenMeteoHttpClient>();
        var date = new DateOnly(2026, 12, 21);

        client.Setup(x => x.GetWeatherForecastAsync(1.5, 2.5, date, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<GetWeatherForecastResponse>(new Error("unavailable", "Weather unavailable")));

        var handler = new GetWeatherCustomToolHandler(client.Object);

        // Act
        var result = await handler.HandleAsync(new(1.5, 2.5, date));

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Weather unavailable");
    }
}
